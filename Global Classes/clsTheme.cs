using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Global_Classes
{
    // Thème commun à toute l'application (mêmes couleurs que Login et Main).
    // Utilisation : clsTheme.Apply(this);  juste après InitializeComponent();
    // Il change seulement les couleurs, les polices et les bordures : rien n'est déplacé.
    public static class clsTheme
    {
        // ---------------- Couleurs ----------------
        public static readonly Color Dark       = Color.FromArgb(17, 24, 39);
        public static readonly Color DarkHover  = Color.FromArgb(55, 65, 81);
        public static readonly Color Accent     = Color.FromArgb(79, 70, 229);
        public static readonly Color AccentDark = Color.FromArgb(67, 56, 202);
        public static readonly Color AccentBg   = Color.FromArgb(238, 242, 255);
        public static readonly Color Text       = Color.FromArgb(31, 41, 55);
        public static readonly Color Muted      = Color.FromArgb(75, 85, 99);
        public static readonly Color Border     = Color.FromArgb(229, 231, 235);
        public static readonly Color RowAlt     = Color.FromArgb(249, 250, 251);
        public static readonly Color Background = Color.White;

        public const string FontName     = "Segoe UI";
        public const string FontNameBold = "Segoe UI Semibold";

        // ---------------- Point d'entrée ----------------
        public static void Apply(Control Root)
        {
            if (Root is Form || Root is UserControl)
                Root.BackColor = Background;

            _StyleTree(Root);
        }

        private static void _StyleTree(Control Parent)
        {
            if (Parent.ContextMenuStrip != null)
                Parent.ContextMenuStrip.Renderer = new clsMenuRenderer();

            foreach (Control c in Parent.Controls)
            {
                _StyleControl(c);

                // Une UserControl s'applique déjà le thème elle-même dans son constructeur
                if (!(c is UserControl))
                    _StyleTree(c);
            }
        }

        private static void _StyleControl(Control c)
        {
            if (c is DataGridView dgv) { StyleGrid(dgv); return; }
            if (c is Button btn) { _StyleButton(btn); return; }
            if (c is LinkLabel lnk) { _StyleLink(lnk); return; }
            if (c is Label lbl) { _StyleLabel(lbl); return; }
            if (c is TextBox txt) { _StyleTextBox(txt); return; }
            if (c is ComboBox cbx) { _StyleComboBox(cbx); return; }
            if (c is GroupBox gb) { _StyleGroupBox(gb); return; }
            if (c is TabControl tc) { tc.Font = _ModernFont(tc.Font); return; }
            if (c is TabPage tp) { tp.BackColor = Background; tp.UseVisualStyleBackColor = false; return; }
            if (c is Panel pnl && !(c is FlowLayoutPanel) && !(c is TableLayoutPanel)) { _StylePanel(pnl); return; }

            if (c is RadioButton || c is CheckBox || c is DateTimePicker)
            {
                c.Font = _ModernFont(c.Font);
                c.ForeColor = Text;
            }
        }

        // ---------------- Polices ----------------
        // Garde la taille et le style, remplace seulement la famille (Arial, Stencil...) par Segoe UI
        private static Font _ModernFont(Font Old)
        {
            if (Old.FontFamily.Name.StartsWith("Segoe"))
                return Old;

            return new Font(FontName, Old.Size, Old.Style, Old.Unit);
        }

        private static bool _IsTitle(Control c)
        {
            return c.Font.Size >= 16F;
        }

        // ---------------- Contrôles ----------------
        private static void _StyleLabel(Label lbl)
        {
            if (_IsTitle(lbl))
            {
                lbl.Font = new Font(FontNameBold, lbl.Font.Size, FontStyle.Bold, lbl.Font.Unit);
                lbl.ForeColor = Accent;
                return;
            }

            lbl.Font = _ModernFont(lbl.Font);

            // On garde les couleurs "spéciales" (rouge pour un message, etc.)
            bool IsDefaultColor = lbl.ForeColor.ToArgb() == Color.Black.ToArgb()
                               || lbl.ForeColor.ToArgb() == SystemColors.ControlText.ToArgb();

            if (IsDefaultColor)
                lbl.ForeColor = lbl.Font.Bold ? Muted : Text;   // "Name:" en gris, la valeur en foncé
        }

        private static void _StyleLink(LinkLabel lnk)
        {
            lnk.Font = _ModernFont(lnk.Font);
            lnk.LinkColor = Accent;
            lnk.ActiveLinkColor = AccentDark;
            lnk.VisitedLinkColor = Accent;
            lnk.LinkBehavior = LinkBehavior.HoverUnderline;
        }

        private static void _StyleTextBox(TextBox txt)
        {
            txt.Font = _ModernFont(txt.Font);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.ForeColor = Text;
            if (!txt.ReadOnly)
                txt.BackColor = Color.White;
        }

        private static void _StyleComboBox(ComboBox cbx)
        {
            cbx.Font = _ModernFont(cbx.Font);
            cbx.FlatStyle = FlatStyle.Flat;
            cbx.BackColor = Color.White;
            cbx.ForeColor = Text;
        }

        private static void _StyleGroupBox(GroupBox gb)
        {
            gb.Font = _ModernFont(gb.Font);
            gb.ForeColor = Muted;
        }

        // Remplace la bordure noire d'un Panel par une bordure gris clair
        private static void _StylePanel(Panel pnl)
        {
            if (pnl.BorderStyle == BorderStyle.None)
                return;

            pnl.BorderStyle = BorderStyle.None;
            pnl.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Border, 1))
                    e.Graphics.DrawRectangle(p, 0, 0, pnl.Width - 1, pnl.Height - 1);
            };
        }

        private static void _StyleButton(Button btn)
        {
            btn.Font = _ModernFont(btn.Font);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            bool IsSecondary = btn.Name.IndexOf("Close", StringComparison.OrdinalIgnoreCase) >= 0
                            || btn.Text.Trim().Equals("Close", StringComparison.OrdinalIgnoreCase)
                            || btn.Text.Trim().Equals("Cancel", StringComparison.OrdinalIgnoreCase);

            if (IsSecondary)
            {
                // Bouton secondaire : blanc avec bordure
                btn.BackColor = Color.White;
                btn.ForeColor = Text;
                btn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
                btn.FlatAppearance.MouseDownBackColor = Border;
            }
            else
            {
                // Bouton principal : violet
                btn.BackColor = Accent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = AccentDark;
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Border;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            // En-têtes
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 44;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(FontNameBold, 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // Lignes
            dgv.DefaultCellStyle.Font = new Font(FontName, 10F);
            dgv.DefaultCellStyle.ForeColor = Text;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = AccentBg;
            dgv.DefaultCellStyle.SelectionForeColor = Accent;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            dgv.RowTemplate.Height = 36;

            if (dgv.ContextMenuStrip != null)
                dgv.ContextMenuStrip.Renderer = new clsMenuRenderer();
        }

        // ---------------- Menus (barre du haut et clic droit) ----------------
        private class clsMenuColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Dark;
            public override Color MenuStripGradientEnd => Dark;

            public override Color MenuItemSelectedGradientBegin => DarkHover;
            public override Color MenuItemSelectedGradientEnd => DarkHover;

            public override Color MenuItemPressedGradientBegin => Accent;
            public override Color MenuItemPressedGradientMiddle => Accent;
            public override Color MenuItemPressedGradientEnd => Accent;

            public override Color MenuItemSelected => AccentBg;
            public override Color MenuItemBorder => AccentBg;

            public override Color MenuBorder => Border;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color SeparatorDark => Border;
            public override Color SeparatorLight => Color.White;
        }

        public class clsMenuRenderer : ToolStripProfessionalRenderer
        {
            public clsMenuRenderer() : base(new clsMenuColors())
            {
                RoundedEdges = false;
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                bool IsTopMenuBar = !e.Item.IsOnDropDown && e.ToolStrip is MenuStrip;

                if (IsTopMenuBar)
                    e.TextColor = Color.White;
                else if (!e.Item.Enabled)
                    e.TextColor = Color.FromArgb(156, 163, 175);
                else if (e.Item.Selected)
                    e.TextColor = Accent;
                else
                    e.TextColor = Text;

                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = e.Item.Selected ? Accent : Color.FromArgb(107, 114, 128);
                base.OnRenderArrow(e);
            }
        }
    }
}
