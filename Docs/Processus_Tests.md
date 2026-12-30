# DVLD : le processus complet des Tests

> Ce document décrit **tout** ce qui a été implémenté pour les tests, depuis le clic sur **« Schedule Vision Test »** jusqu'à l'enregistrement du résultat.
> Il suit l'ordre des clics de l'utilisateur et explique, pour chaque étape, **quel formulaire**, **quelle fonction** et **quelle requête SQL** sont utilisés.

---

## Sommaire

1. [Vue d'ensemble](#1-vue-densemble)
2. [Les tables de la base de données](#2-les-tables-de-la-base-de-données)
3. [Les fichiers et les 3 couches](#3-les-fichiers-et-les-3-couches)
4. [Étape 1 : clic sur « Schedule Vision Test »](#4-étape-1--clic-sur--schedule-vision-test-)
5. [Étape 2 : ouverture de frmTestAppointments](#5-étape-2--ouverture-de-frmtestappointments)
6. [Étape 3 : ajouter un rendez-vous](#6-étape-3--ajouter-un-rendez-vous)
7. [Étape 4 : modifier un rendez-vous (Edit)](#7-étape-4--modifier-un-rendez-vous-edit)
8. [Étape 5 : passer le test (Take Test)](#8-étape-5--passer-le-test-take-test)
9. [Référence de toutes les fonctions](#9-référence-de-toutes-les-fonctions)
10. [Les règles métier](#10-les-règles-métier)
11. [Scénario complet avec les données](#11-scénario-complet-avec-les-données)
12. [NULL et -1 : la règle à retenir](#12-null-et--1--la-règle-à-retenir)
13. [Points à corriger et travail restant](#13-points-à-corriger-et-travail-restant)

---

## 1. Vue d'ensemble

```
frmDrivingLicenseApplications
   │  clic droit sur une demande → "Schedule Vision Test"
   ▼
frmTestAppointments  (infos de la demande + liste des rendez-vous)
   │
   ├── [Image +]  → vérifications → frmScheduleTest (mode AddNew)
   │                                   Save : [Retake ?] INSERT Applications
   │                                          INSERT TestAppointments
   │
   ├── [Edit]     → frmScheduleTest (mode Update)
   │                                   Save : UPDATE TestAppointments (date)
   │
   └── [Take Test]→ vérification → frmTakeTest
                                       Save : INSERT Tests
                                              UPDATE TestAppointments (IsLocked = 1)
   │
   ▼
Après chaque fermeture : rafraîchir la liste (+ "Passed Tests" après Take Test)
```

**Le principe du système :**

- Une demande de permis local doit réussir **3 tests, dans l'ordre** : Vision (1), Written (2), Street (3).
- Pour passer un test, il faut d'abord un **rendez-vous** (`TestAppointments`).
- Le jour du test, on enregistre le **résultat** (`Tests`) et on **ferme** le rendez-vous (`IsLocked = 1`).
- Après un **échec**, le nouveau rendez-vous est un **Retake** : le candidat paie une demande « Retake Test » (5) **en plus** des frais du test.

---

## 2. Les tables de la base de données

### 2.1 `TestTypes` : les 3 tests et leurs prix

| TestTypeID | TestTypeTitle | TestTypeFees |
|---|---|---|
| 1 | Vision Test | 10 |
| 2 | Written (Theory) Test | 20 |
| 3 | Practical (Street) Test | 30 |

### 2.2 `ApplicationTypes` : la liste des prix des services

| ApplicationTypeID | ApplicationTypeTitle | ApplicationFees |
|---|---|---|
| 1 | New Local Driving License Service | 15 |
| … | … | … |
| **8** | **Retake Test** | **5** |

> ⚠️ Dans cette base, **Retake Test a l'ID 8** (pas 7). Le code utilise donc `8`.

### 2.3 `TestAppointments` : les rendez-vous

| Colonne | Type | Rôle |
|---|---|---|
| TestAppointmentID | int (auto) | Numéro du rendez-vous |
| TestTypeID | int | Quel test (1, 2, 3) → `TestTypes` |
| LocalDrivingLicenseApplicationID | int | Quelle demande → `LocalDrivingLicenseApplications` |
| AppointmentDate | smalldatetime | Date du rendez-vous |
| PaidFees | smallmoney | Frais du **test** payés |
| CreatedByUserID | int | Utilisateur qui l'a créé → `Users` |
| IsLocked | bit (défaut 0) | 0 = ouvert, 1 = fermé (test déjà passé) |
| **RetakeTestApplicationID** | int, **NULL autorisé** | N° de la demande Retake → `Applications`. **NULL** = premier essai |

Clé étrangère ajoutée : `FK_TestAppointments_Applications_Retake` (RetakeTestApplicationID → Applications.ApplicationID).

### 2.4 `Tests` : les résultats

| Colonne | Type | Rôle |
|---|---|---|
| TestID | int (auto) | Numéro du résultat |
| TestAppointmentID | int | Quel rendez-vous → `TestAppointments` |
| TestResult | bit | 1 = réussi, 0 = échoué |
| Notes | nvarchar, NULL autorisé | Remarques de l'examinateur |
| CreatedByUserID | int | Utilisateur qui a saisi le résultat |

### 2.5 `Applications` : les demandes (dont les demandes Retake)

| Colonne | Valeur pour une demande Retake |
|---|---|
| ApplicantPersonID | la personne de la demande de permis |
| ApplicationDate | maintenant |
| ApplicationTypeID | **8** |
| ApplicationStatus | **3 (Completed)** : à mettre explicitement, sinon la base met **1 (New)** par défaut |
| LastStatusDate | maintenant |
| PaidFees | **5** |
| CreatedByUserID | l'utilisateur connecté |

### 2.6 Les liens entre les tables

```
People ◄── Applications ◄── LocalDrivingLicenseApplications ◄── TestAppointments ◄── Tests
                ▲                                                    │
                └──────────── RetakeTestApplicationID ───────────────┘
TestTypes ◄── TestAppointments.TestTypeID
ApplicationTypes ◄── Applications.ApplicationTypeID
```

---

## 3. Les fichiers et les 3 couches

| Couche | Fichier | Rôle |
|---|---|---|
| **Data Access** | `DVLD_DataAccessLayer/clsTestAppointmentsData.cs` | SQL des rendez-vous |
| | `DVLD_DataAccessLayer/clsTestsData.cs` | SQL des résultats |
| | `DVLD_DataAccessLayer/clsLocalDrivingLicenseApplicationsData.cs` | `GetTrialsCount`, `GetPassedTestCount` |
| **Business** | `DVLD_BusinessLayer/clsTestAppointment.cs` | Objet rendez-vous (Mode, Find, Save) |
| | `DVLD_BusinessLayer/clsTest.cs` | Objet résultat (Save, DoesPassTestType) |
| | `DVLD_BusinessLayer/clsLocalDrivingLicenseApplication.cs` | `GetTrialsCount`, `GetALLPassedTestsCount` |
| | `clsApplication`, `clsApplicationTypes`, `clsTestTypes`, `clsLicenseClasses`, `clsPerson` | Classes réutilisées |
| **Presentation** | `Applications/frmDrivingLicenseApplications.cs` | Point de départ (menu) |
| | `Tests/Test Types/frmTestAppointments.cs` | Liste des rendez-vous d'un test |
| | `Tests/frmScheduleTest.cs` | Ajouter / modifier un rendez-vous |
| | `Tests/frmTakeTest.cs` | Saisir le résultat |
| | `Applications/Controls/ctrlApplicationBasicInfo.cs` | Infos de la demande (réutilisé) |
| | `Global Classes/clsGlobal.cs` | `clsGlobal.CurrentUser` (utilisateur connecté) |

**La règle des couches :**

```
Formulaire (Presentation)  →  appelle  →  Business  →  appelle  →  Data Access  →  SQL  →  Base
Le formulaire ne parle JAMAIS directement à la base.
```

---

## 4. Étape 1 : clic sur « Schedule Vision Test »

**Fichier :** `Applications/frmDrivingLicenseApplications.cs`

1. L'utilisateur fait un **clic droit** sur une demande dans `dgvDrivingApplications`.
2. `ctxLocalDriving_Opening` : si aucune ligne n'est sélectionnée → `e.Cancel = true` (le menu ne s'ouvre pas).
3. Il clique sur **« Schedule Vision Test »** → `scheduleVisionTestToolStripMenuItem_Click` :

```csharp
frmTestAppointments visionTest =
    new frmTestAppointments((int)dgvDrivingApplications.CurrentRow.Cells[0].Value);
visionTest.ShowDialog();
```

| Ce qui est envoyé | Valeur |
|---|---|
| `LocalDrivingAppID` | La colonne 0 de la ligne = **LocalDrivingLicenseApplicationID** |

---

## 5. Étape 2 : ouverture de frmTestAppointments

**Fichier :** `Tests/Test Types/frmTestAppointments.cs`

### 5.1 Le constructeur

```csharp
int _LocalDrivingApplicationID;   // reçu
int _TestTypeID = 1;              // Vision (pour l'instant fixé à 1)
```

### 5.2 Le Load : `frmVisionTestAppointments_Load`

Il fait **deux choses** :

#### a) `ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingApplicationID)`

Le UserControl remplit la partie haute du formulaire en suivant les clés étrangères :

| Appel | Pour afficher |
|---|---|
| `clsLocalDrivingLicenseApplication.FindByID(id)` | D.L.App ID |
| `clsApplication.Find(LocalApp.ApplicationID)` | ID, Status, Fees, Dates |
| `clsLicenseClasses.Find(LocalApp.LicenseClassID)` | Applied For License |
| `clsApplicationTypes.Find(App.ApplicationTypeID)` | Type |
| `clsPerson.Find(App.ApplicantPersonID)` | Applicant (nom complet) |
| `clsUser.Find(App.CreatedByUserID)` | Created By |
| `clsLocalDrivingLicenseApplication.GetALLPassedTestsCount(id)` | **Passed Tests : x/3** |

Requête de `GetPassedTestCount` (Data) :

```sql
SELECT COUNT(CASE WHEN Tests.TestResult = 1 THEN 1 END)
FROM LocalDrivingLicenseApplications
LEFT JOIN TestAppointments ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
LEFT JOIN Tests ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;
```

→ Compte les tests **réussis** de la demande.

#### b) `_RefreshAppointmentsList()`

```csharp
DataTable dt = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingApplicationID, _TestTypeID);
dgvAllAppointments.DataSource = dt;
lblDrivingApplicationsRecords.Text = dt.Rows.Count.ToString();
```

Chemin : `frmTestAppointments` → `clsTestAppointment.GetApplicationTestAppointmentsPerTestType` → `clsTestAppointmentsData.GetApplicationTestAppointmentsPerTestType`

```sql
SELECT TestAppointmentID, AppointmentDate, PaidFees, IsLocked
FROM TestAppointments
WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
  AND TestTypeID = @TestTypeID
ORDER BY TestAppointmentID DESC;
```

→ Les rendez-vous **de cette demande** pour **ce test**, du plus récent au plus ancien.
→ La colonne 0 du tableau = **TestAppointmentID** (utilisée par Edit et Take Test).

> 💡 Cette fonction est appelée **à l'ouverture** et **après chaque fermeture** d'un formulaire enfant. `ShowDialog()` **attend** la fermeture du formulaire : le code écrit juste après ne s'exécute qu'à ce moment-là.

---

## 6. Étape 3 : ajouter un rendez-vous

### 6.1 Le clic sur l'image « + » : `pictureBox3_Click` (frmTestAppointments)

Deux **vérifications** avant d'ouvrir le formulaire :

| Ordre | Vérification | Fonction | Si vrai |
|---|---|---|---|
| 1 | A-t-il **déjà réussi** ce test ? | `clsTest.DoesPassTestType(App, TestType)` | Message « already passed » → STOP |
| 2 | A-t-il un **rendez-vous ouvert** ? | `clsTestAppointment.HasActiveAppointment(App, TestType)` | Message « active appointment » → STOP |

Requête de `DoesPassTestType` (clsTestsData) :

```sql
SELECT TOP 1 1
FROM Tests
INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
  AND TestAppointments.TestTypeID = @TestTypeID
  AND Tests.TestResult = 1;
```

Requête de `HasActiveAppointment` (clsTestAppointmentsData) :

```sql
SELECT TOP 1 1 FROM TestAppointments
WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
  AND TestTypeID = @TestTypeID
  AND IsLocked = 0;
```

> `TOP 1 1` = « réponds juste 1 dès que tu trouves une ligne ». Résultat `null` → rien trouvé → `false`.

Si tout est bon :

```csharp
frmScheduleTest ScheduleTest = new frmScheduleTest(_LocalDrivingApplicationID, _TestTypeID);  // pas de 3e paramètre → AddNew
ScheduleTest.ShowDialog();
_RefreshAppointmentsList();
```

### 6.2 Le constructeur de frmScheduleTest

**Fichier :** `Tests/frmScheduleTest.cs`

```csharp
public frmScheduleTest(int LocalDrivingLicenseAppID, int TestTypeID, int TestAppointmentID = -1)
```

| Paramètre | Rôle |
|---|---|
| `LocalDrivingLicenseAppID` | La demande |
| `TestTypeID` | Le test (1, 2, 3) |
| `TestAppointmentID` | **Optionnel**. `-1` = **AddNew**, sinon = **Update** (Edit) |

```csharp
_Mode = (TestAppointmentID == -1) ? enMode.AddNew : enMode.Update;
```

Champs du formulaire :

| Champ | Rôle |
|---|---|
| `_Mode` | AddNew ou Update |
| `_LocalAppID`, `_TestTypeID`, `_TestAppointmentID` | Reçus du constructeur |
| `_Appointment` | L'objet `clsTestAppointment` qui sera sauvegardé |
| `_ApplicantPersonID` | Pour créer la demande Retake |
| `_Trials` | Nombre d'essais déjà faits |
| `_TestFees` | Frais du test |
| `_RetakeFees` | Frais du Retake (0 ou 5) |

### 6.3 Le Load : `LoadApplicationInfo()` (partie commune aux deux modes)

| Ordre | Appel | Résultat |
|---|---|---|
| 1 | `clsLocalDrivingLicenseApplication.FindByID(_LocalAppID)` | La demande (null → message, STOP) |
| 2 | `clsLicenseClasses.Find(LicenseClassID)` | `lblDClass` |
| 3 | `clsApplication.Find(ApplicationID)` | → `_ApplicantPersonID` |
| 4 | `clsPerson.Find(ApplicantPersonID)` | `lblName` |
| 5 | `clsTestTypes.Find(_TestTypeID)` | `_TestFees`, `lblFees` |
| 6 | `clsLocalDrivingLicenseApplication.GetTrialsCount(_LocalAppID, _TestTypeID)` | `_Trials`, `lblTrial` |

Requête de `GetTrialsCount` (clsLocalDrivingLicenseApplicationsData) :

```sql
SELECT COUNT(*)
FROM TestAppointments
INNER JOIN Tests ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
  AND TestAppointments.TestTypeID = @TestTypeID;
```

→ **Trial = nombre de fois où il a déjà PASSÉ ce test** (ligne dans `Tests`). Un rendez-vous pas encore passé ne compte pas.

### 6.4 Le Load : partie **AddNew**

```
_Appointment = new clsTestAppointment();      → Mode = AddNew dans la classe
dtpDate.MinDate = DateTime.Today;             → pas de date dans le passé
dtpDate.Value   = DateTime.Now;

Trials > 0 ?
   OUI → RETAKE : RetakeFees = clsApplicationTypes.Find(8).ApplicationFees  (5)
                  gbRetakeTest.Enabled = true
   NON → premier essai : RetakeFees = 0
                  gbRetakeTest.Enabled = false

lblAppFees   = RetakeFees
lblTestAppID = "N/A"                          → la demande Retake n'existe pas encore
lblTotalFees = TestFees + RetakeFees
```

> ⚠️ `MinDate = DateTime.Today` (minuit) et non `DateTime.Now` : sinon une valeur à minuit serait plus petite que MinDate → exception.

### 6.5 Le Save en mode AddNew : `btnSave_Click`

```
① Si _Mode == AddNew ET _Trials > 0  → créer la demande Retake
      clsApplication RetakeApp = new clsApplication();
      ApplicantPersonID = _ApplicantPersonID
      ApplicationDate   = Now
      ApplicationTypeID = 8
      ApplicationStatus = Completed (3)
      LastStatusDate    = Now
      PaidFees          = _RetakeFees (5)
      CreatedByUserID   = clsGlobal.CurrentUser.UserID
      RetakeApp.Save()        → échec : message, STOP
      _Appointment.RetakeTestApplicationID = RetakeApp.ApplicationID
      lblTestAppID = RetakeApp.ApplicationID

② Si _Mode == AddNew → remplir le rendez-vous
      TestTypeID = _TestTypeID
      LocalDrivingLicenseApplicationID = _LocalAppID
      PaidFees = _TestFees
      CreatedByUserID = clsGlobal.CurrentUser.UserID
      IsLocked = false
      (RetakeTestApplicationID reste à -1 si ce n'est pas un retake)

③ _Appointment.AppointmentDate = dtpDate.Value

④ _Appointment.Save()
      succès → message + _Mode = Update  (un 2e clic sur Save modifiera, sans recréer)
      échec  → message d'erreur
```

**Chemin de ① :** `clsApplication.Save()` → `_AddNewApplication()` → `clsApplicationData.AddNewApplication(...)` → `INSERT INTO Applications ... SELECT SCOPE_IDENTITY();`

**Chemin de ④ :** `clsTestAppointment.Save()` → (Mode AddNew) `_AddNewTestAppointment()` → `clsTestAppointmentsData.AddNewTestAppointment(...)`

```sql
INSERT INTO TestAppointments
  (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
   PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID)
VALUES
  (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate,
   @PaidFees, @CreatedByUserID, @IsLocked, @RetakeTestApplicationID);
SELECT SCOPE_IDENTITY();
```

- `RetakeTestApplicationID == -1` → on envoie `DBNull.Value` (NULL)
- `SCOPE_IDENTITY()` renvoie le nouvel ID → mis dans `TestAppointmentID`
- Dans la classe, après succès : `Mode = Update`

**Résumé des tables touchées par le Save (AddNew) :**

| Cas | Tables |
|---|---|
| Premier essai (Trials = 0) | `TestAppointments` (RetakeTestApplicationID = NULL) |
| Retake (Trials > 0) | `Applications` (type 8, 5) **puis** `TestAppointments` (RetakeTestApplicationID = l'ID créé) |
| — | `Tests` : **jamais** au Save (seulement au Take Test) |

> **Pourquoi cet ordre ?** Le rendez-vous a besoin de l'ID de la demande Retake → il faut la créer **avant**.

---

## 7. Étape 4 : modifier un rendez-vous (Edit)

### 7.1 Le clic sur « Edit » : `editToolStripMenuItem_Click` (frmTestAppointments)

```csharp
if (dgvAllAppointments.CurrentRow == null) return;
int TestAppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

frmScheduleTest ScheduleTest = new frmScheduleTest(_LocalDrivingApplicationID, _TestTypeID, TestAppointmentID);  // 3e paramètre → Update
ScheduleTest.ShowDialog();
_RefreshAppointmentsList();
```

### 7.2 Le Load : partie **Update**

```
_Appointment = clsTestAppointment.Find(_TestAppointmentID);
      null → message, Save désactivé, STOP

dtpDate.MinDate = (date du RDV < aujourd'hui) ? date du RDV : aujourd'hui
dtpDate.Value   = _Appointment.AppointmentDate
lblFees         = _Appointment.PaidFees

Le Retake se lit sur le RENDEZ-VOUS (pas sur Trials) :
   _Appointment.RetakeTestApplicationID != -1 ?
      OUI → RetakeFees = clsApplication.Find(RetakeTestApplicationID).PaidFees
            gbRetakeTest.Enabled = true
            lblTestAppID = RetakeTestApplicationID
      NON → gbRetakeTest.Enabled = false, lblTestAppID = "N/A"

lblTotalFees = PaidFees + RetakeFees

_Appointment.IsLocked ?
   OUI → message "locked", dtpDate et Save désactivés (le test a déjà été passé)
```

**Chemin de Find :** `clsTestAppointment.Find(id)` → `clsTestAppointmentsData.GetTestAppointmentInfoByID(id, ref ...)`

```sql
SELECT * FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID;
```

- Les paramètres `ref` = des « boîtes vides » que la fonction remplit.
- `RetakeTestApplicationID` NULL dans la base → **-1** dans le code.
- Si trouvé : le constructeur **privé** crée l'objet avec `Mode = Update`.

### 7.3 Le Save en mode Update

```
① Pas de demande Retake (condition _Mode == AddNew fausse) → jamais recréée
② Pas de remplissage (condition _Mode == AddNew fausse)
③ _Appointment.AppointmentDate = dtpDate.Value   → seule la DATE change
④ _Appointment.Save()  → Mode Update → _UpdateTestAppointment()
```

**Chemin :** `clsTestAppointment._UpdateTestAppointment()` → `clsTestAppointmentsData.UpdateTestAppointment(TestAppointmentID, AppointmentDate, IsLocked)`

```sql
UPDATE TestAppointments SET
    AppointmentDate = @AppointmentDate,
    IsLocked = @IsLocked
WHERE TestAppointmentID = @TestAppointmentID;
```

> ⚠️ Le `WHERE` est indispensable : sans lui, **toutes** les lignes seraient modifiées.
> Cette même fonction sert à **Edit** (la date change) et à **Take Test** (IsLocked passe à 1).

---

## 8. Étape 5 : passer le test (Take Test)

### 8.1 Le clic sur « Take Test » : `takeTestToolStripMenuItem_Click` (frmTestAppointments)

```
① Ligne sélectionnée ? sinon STOP
② TestAppointmentID = Cells[0]
③ clsTestAppointment.Find(ID)    → null : message, STOP
④ Appointment.IsLocked ?          → OUI : "already taken", STOP (un RDV ne se passe qu'une fois)
⑤ new frmTakeTest(TestAppointmentID, _TestTypeID).ShowDialog()
⑥ Après fermeture :
      _RefreshAppointmentsList()                                   → le RDV apparaît fermé
      ctrlApplicationBasicInfo1.LoadApplicationInfo(App)           → "Passed Tests" mis à jour
```

### 8.2 Le Load de frmTakeTest : `_LoadTestInfo()`

**Fichier :** `Tests/frmTakeTest.cs`

| Ordre | Appel | Pour afficher |
|---|---|---|
| 1 | `clsTestAppointment.Find(_TestAppointmentID)` | → `_Appointment` (null → Save désactivé, STOP) |
| 2 | `clsLocalDrivingLicenseApplication.FindByID(_Appointment.LocalDrivingLicenseApplicationID)` | `lblDrivingLicenseApplicationID` |
| 3 | `clsLicenseClasses.Find(...)` | `lblDClass` |
| 4 | `clsApplication.Find(...)` → `clsPerson.Find(...)` | `lblName` |
| 5 | `clsTestTypes.Find(_TestTypeID)` | `groupBox1.Text` (titre du test) |
| 6 | `GetTrialsCount(App, TestType)` | `lblTrial` |
| — | `_Appointment.AppointmentDate` | `lblDate` |
| — | `_Appointment.PaidFees` | `lblFees` |
| — | « Not Taken Yet » | `lblTestID` |

Valeurs par défaut : `rbPass.Checked = true`, `txtNotes = ""`.
Sécurité : si `_Appointment.IsLocked` → message + `_DisableForm()`.

`_DisableForm()` désactive : `btnSave`, `rbPass`, `rbFail`, `txtNotes`.

### 8.3 Le Save : `btnSave_Click`

```
① Confirmation (Yes/No) : "After that you cannot change the result"
      No → STOP

② INSERT du résultat
      clsTest Test = new clsTest();
      TestAppointmentID = _TestAppointmentID
      TestResult        = rbPass.Checked     (true = 1 réussi, false = 0 échoué)
      Notes             = txtNotes.Text.Trim()
      CreatedByUserID   = clsGlobal.CurrentUser.UserID
      Test.Save()        → échec : message, STOP

③ Fermer le rendez-vous
      _Appointment.IsLocked = true
      _Appointment.Save()   → Mode Update → UPDATE TestAppointments
      échec : message, STOP

④ Succès
      lblTestID = Test.TestID
      message
      _DisableForm()
```

**Chemin de ② :** `clsTest.Save()` → `clsTestsData.AddNewTest(...)`

```sql
INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
SELECT SCOPE_IDENTITY();
```

- Notes vide → `DBNull.Value` (NULL)
- `clsTest` n'a **pas** de Mode ni d'Update : un résultat est **définitif**.

> ⚠️ **L'ordre compte :** d'abord `Tests`, ensuite `IsLocked`. Si on fermait d'abord le rendez-vous et que l'INSERT échouait, on aurait un rendez-vous fermé **sans résultat**.

**Tables touchées par Take Test :** `Tests` (INSERT) + `TestAppointments` (UPDATE IsLocked = 1).

---

## 9. Référence de toutes les fonctions

### 9.1 Data Access : `clsTestAppointmentsData`

| Fonction | Paramètres | Renvoie | SQL | Appelée par |
|---|---|---|---|---|
| `AddNewTestAppointment` | TestTypeID, LocalAppID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID | nouvel ID (int) | `INSERT … SELECT SCOPE_IDENTITY()` | `clsTestAppointment._AddNewTestAppointment` |
| `UpdateTestAppointment` | TestAppointmentID, AppointmentDate, IsLocked | bool | `UPDATE … WHERE TestAppointmentID` | `clsTestAppointment._UpdateTestAppointment` |
| `GetTestAppointmentInfoByID` | ID + 7 `ref` | bool (trouvé ?) | `SELECT * … WHERE TestAppointmentID` | `clsTestAppointment.Find` |
| `GetApplicationTestAppointmentsPerTestType` | LocalAppID, TestTypeID | DataTable | `SELECT 4 colonnes … ORDER BY DESC` | `clsTestAppointment.GetApplicationTestAppointmentsPerTestType` |
| `HasActiveAppointment` | LocalAppID, TestTypeID | bool | `SELECT TOP 1 1 … IsLocked = 0` | `clsTestAppointment.HasActiveAppointment` |

### 9.2 Data Access : `clsTestsData`

| Fonction | Paramètres | Renvoie | SQL | Appelée par |
|---|---|---|---|---|
| `AddNewTest` | TestAppointmentID, TestResult, Notes, CreatedByUserID | nouvel ID (int) | `INSERT INTO Tests … SCOPE_IDENTITY()` | `clsTest.Save` |
| `DoesPassTestType` | LocalAppID, TestTypeID | bool | `SELECT TOP 1 1 … JOIN … TestResult = 1` | `clsTest.DoesPassTestType` |

### 9.3 Data Access : `clsLocalDrivingLicenseApplicationsData` (parties tests)

| Fonction | Paramètres | Renvoie | Rôle |
|---|---|---|---|
| `GetTrialsCount` | LocalAppID, TestTypeID | int | Nombre de tests **passés** pour ce type |
| `GetPassedTestCount` | LocalAppID | int | Nombre de tests **réussis** (x/3) |

### 9.4 Business : `clsTestAppointment`

| Membre | Type | Rôle |
|---|---|---|
| `enMode { AddNew, Update }` + `Mode` | enum | Décide si `Save()` fait INSERT ou UPDATE |
| 8 propriétés (une par colonne) | — | `RetakeTestApplicationID = -1` → pas de Retake |
| `clsTestAppointment()` | constructeur public | Valeurs par défaut, `Mode = AddNew` |
| `clsTestAppointment(…8 paramètres)` | constructeur **privé** | Utilisé par `Find`, `Mode = Update` |
| `Find(id)` | static | Objet ou `null` |
| `_AddNewTestAppointment()` | privée | INSERT, met à jour `TestAppointmentID` |
| `_UpdateTestAppointment()` | privée | UPDATE (date + IsLocked) |
| `Save()` | publique | AddNew → INSERT puis `Mode = Update` ; Update → UPDATE |
| `GetApplicationTestAppointmentsPerTestType(App, Type)` | static | DataTable pour le tableau |
| `HasActiveAppointment(App, Type)` | static | bool |

### 9.5 Business : `clsTest`

| Membre | Rôle |
|---|---|
| `TestID`, `TestAppointmentID`, `TestResult` (bool), `Notes`, `CreatedByUserID` | Propriétés |
| `clsTest()` | Valeurs par défaut |
| `Save()` | INSERT uniquement (résultat définitif) |
| `DoesPassTestType(App, Type)` (static) | A-t-il réussi ce test ? |

### 9.6 Business : `clsLocalDrivingLicenseApplication` (parties tests)

| Fonction | Rôle |
|---|---|
| `GetTrialsCount(LocalDrivingID, TestTypeID)` | → Data `GetTrialsCount` |
| `GetALLPassedTestsCount(LocalDrivingID)` | → Data `GetPassedTestCount` |

### 9.7 Presentation

| Formulaire | Fonction / événement | Rôle |
|---|---|---|
| `frmDrivingLicenseApplications` | `ctxLocalDriving_Opening` | Bloque le menu sans ligne sélectionnée |
| | `scheduleVisionTestToolStripMenuItem_Click` | Ouvre `frmTestAppointments(LocalAppID)` |
| `frmTestAppointments` | `frmVisionTestAppointments_Load` | Infos de la demande + liste |
| | `_RefreshAppointmentsList()` | Recharge le tableau + compteur |
| | `pictureBox3_Click` | Vérifications → `frmScheduleTest` (AddNew) |
| | `editToolStripMenuItem_Click` | `frmScheduleTest` (Update) |
| | `takeTestToolStripMenuItem_Click` | Vérification IsLocked → `frmTakeTest` |
| | `btnClose_Click` | Ferme |
| `frmScheduleTest` | constructeur (3e paramètre optionnel) | Choisit le mode |
| | `frmScheduleTest_Load` → `LoadApplicationInfo()` | Affichage selon le mode |
| | `btnSave_Click` | [Retake] + INSERT ou UPDATE |
| | `btnClose_Click` | Ferme |
| `frmTakeTest` | `frmTakeVisionTest_Load` → `_LoadTestInfo()` | Affichage du rendez-vous |
| | `_DisableForm()` | Bloque les contrôles |
| | `btnSave_Click` | INSERT Tests + lock |
| | `btnClose_Click` | Ferme |

---

## 10. Les règles métier

| # | Règle | Où elle est appliquée |
|---|---|---|
| 1 | Pas de nouveau rendez-vous si le test est **déjà réussi** | `pictureBox3_Click` → `DoesPassTestType` |
| 2 | Un seul rendez-vous **ouvert** à la fois par test | `pictureBox3_Click` → `HasActiveAppointment` |
| 3 | Trials = 0 → premier essai, frais = test seulement | `frmScheduleTest` (AddNew) |
| 4 | Trials > 0 → **Retake** : demande type 8 (5) + frais du test | `frmScheduleTest` (AddNew + Save) |
| 5 | La demande Retake est créée **avant** le rendez-vous | `btnSave_Click` de frmScheduleTest |
| 6 | En Edit : seule la **date** change, pas de nouvelle demande Retake | `frmScheduleTest` (Update) |
| 7 | Pas de date dans le passé | `dtpDate.MinDate` |
| 8 | Un rendez-vous **fermé** ne se modifie pas et ne se passe pas | Edit (Load) + Take Test (clic + Load) |
| 9 | Confirmation avant d'enregistrer un résultat | `btnSave_Click` de frmTakeTest |
| 10 | D'abord INSERT `Tests`, ensuite `IsLocked = 1` | `btnSave_Click` de frmTakeTest |
| 11 | Un résultat est **définitif** (pas d'Update) | `clsTest` |

---

## 11. Scénario complet avec les données

Ahmed, demande locale **32**. Lignes créées dans l'ordre :

| # | Action | Table | Ligne créée / modifiée |
|---|---|---|---|
| 1 | Ajouter RDV Vision (Trials = 0) | TestAppointments | **72** : Test 1, Fees 10, IsLocked 0, Retake **NULL** |
| 2 | Take Test → **Fail** | Tests | TestID 50 : RDV 72, Result **0** |
| | | TestAppointments | 72 → IsLocked **1** |
| 3 | Ajouter RDV Vision (Trials = 1 → Retake) | Applications | **41** : Type **8**, Status 3, Fees **5** |
| | | TestAppointments | **73** : Test 1, Fees 10, IsLocked 0, Retake **41** |
| 4 | Edit RDV 73 (nouvelle date) | TestAppointments | 73 → AppointmentDate modifiée (rien d'autre) |
| 5 | Take Test → **Pass** | Tests | TestID 51 : RDV 73, Result **1** |
| | | TestAppointments | 73 → IsLocked **1** |
| 6 | Essayer d'ajouter un RDV Vision | — | Bloqué : « already passed » |

**Total payé pour le Vision Test :** 10 + 5 + 10 = **25**. « Passed Tests » = **1/3**.

Requêtes pour vérifier :

```sql
SELECT TOP 5 * FROM TestAppointments ORDER BY TestAppointmentID DESC;
SELECT TOP 5 * FROM Tests            ORDER BY TestID DESC;
SELECT TOP 5 * FROM Applications     ORDER BY ApplicationID DESC;
```

---

## 12. NULL et -1 : la règle à retenir

Un `int` en C# **ne peut pas** valoir NULL. On utilise donc **-1** dans le code pour dire « pas de valeur ».

| Sens | Où | Règle |
|---|---|---|
| Code → Base | `AddNewTestAppointment` | `RetakeTestApplicationID == -1` → `DBNull.Value` |
| Base → Code | `GetTestAppointmentInfoByID` | `DBNull` → `-1` |
| Code → Base | `AddNewTest` | Notes vide → `DBNull.Value` |

> ⚠️ Ne jamais envoyer `0` ou `-1` dans `RetakeTestApplicationID` : la clé étrangère refuserait l'insertion (l'ApplicationID 0 ou -1 n'existe pas).

**NULL ≠ 0 :** NULL = « pas de valeur », 0 = « la demande n° 0 » (qui n'existe pas).

---

## 13. Points à corriger et travail restant

### 🔴 À corriger tout de suite

**`UpdateTestAppointment` : il manque le paramètre `@IsLocked`.**
La requête contient `IsLocked = @IsLocked`, mais la valeur n'est jamais ajoutée à la commande → erreur SQL *« Must declare the scalar variable @IsLocked »* → **Edit et Take Test plantent**.

Dans `clsTestAppointmentsData.UpdateTestAppointment`, ajouter après `@AppointmentDate` :

```csharp
command.Parameters.AddWithValue("@IsLocked", IsLocked);
```

### 🟡 Améliorations

| # | Remarque |
|---|---|
| 1 | Si la demande Retake est créée mais que l'INSERT du rendez-vous échoue, il reste une demande Retake **sans rendez-vous** (rare). |
| 2 | Les fonctions Data relancent les exceptions (`throw`), mais les formulaires n'ont pas de `try/catch` → fenêtre d'erreur .NET au lieu d'un message propre. |
| 3 | Les noms des méthodes Load sont restés `frmVisionTestAppointments_Load` / `frmTakeVisionTest_Load` après le renommage des formulaires. Ça fonctionne (les événements sont reliés), mais ce n'est pas cohérent. |
| 4 | Les deux formulaires ont été renommés en `frmTestAppointments` et `frmTakeTest`, mais le type de test est encore **fixé à 1** dans frmTestAppointments (`_TestTypeID = 1`). |

### ⏭️ Travail restant pour Written (2) et Street (3)

| # | À faire |
|---|---|
| 1 | Ajouter un 2e paramètre `TestTypeID` au constructeur de `frmTestAppointments` |
| 2 | Dans `frmDrivingLicenseApplications` : menus « Schedule Written Test » (2) et « Schedule Street Test » (3) |
| 3 | Changer le titre et l'image de `frmTestAppointments` selon le test |
| 4 | Vérifier que **le test précédent est réussi** : `clsTest.DoesPassTestType(App, TestTypeID - 1)` |
| 5 | Activer / désactiver les menus selon « Passed Tests » (dans `ctxLocalDriving_Opening`) |
| 6 | Après les 3 tests réussis : délivrer le permis (`Licenses`) et passer la demande en `Completed` |
