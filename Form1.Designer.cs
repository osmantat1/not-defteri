namespace NotDefteri;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        
        this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yeniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.acToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.cikisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        
        this.duzenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.geriAlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kopyalaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yapistirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
        this.tumunuSecToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        
        this.bicimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.sozcukKaydirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yaziTipiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        
        this.gorunumToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.arkaPlanRengiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yaziRengiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

        this.txtMetin = new System.Windows.Forms.TextBox();
        this.fontDialog1 = new System.Windows.Forms.FontDialog();
        this.colorDialog1 = new System.Windows.Forms.ColorDialog();
        
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();

        this.menuStrip1.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();
        
        // menuStrip1
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.duzenToolStripMenuItem,
            this.bicimToolStripMenuItem,
            this.gorunumToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 24);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";
        
        // dosyaToolStripMenuItem
        this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniToolStripMenuItem,
            this.acToolStripMenuItem,
            this.kaydetToolStripMenuItem,
            this.toolStripSeparator1,
            this.cikisToolStripMenuItem});
        this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
        this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
        this.dosyaToolStripMenuItem.Text = "Dosya";
        
        // yeniToolStripMenuItem
        this.yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
        this.yeniToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yeniToolStripMenuItem.Text = "Yeni";
        this.yeniToolStripMenuItem.Click += new System.EventHandler(this.yeniToolStripMenuItem_Click);
        
        // acToolStripMenuItem
        this.acToolStripMenuItem.Name = "acToolStripMenuItem";
        this.acToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.acToolStripMenuItem.Text = "Aç";
        this.acToolStripMenuItem.Click += new System.EventHandler(this.acToolStripMenuItem_Click);
        
        // kaydetToolStripMenuItem
        this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kaydetToolStripMenuItem.Text = "Kaydet";
        this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);
        
        // toolStripSeparator1
        this.toolStripSeparator1.Name = "toolStripSeparator1";
        this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
        
        // cikisToolStripMenuItem
        this.cikisToolStripMenuItem.Name = "cikisToolStripMenuItem";
        this.cikisToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.cikisToolStripMenuItem.Text = "Çıkış";
        this.cikisToolStripMenuItem.Click += new System.EventHandler(this.cikisToolStripMenuItem_Click);
        
        // duzenToolStripMenuItem
        this.duzenToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.geriAlToolStripMenuItem,
            this.kesToolStripMenuItem,
            this.kopyalaToolStripMenuItem,
            this.yapistirToolStripMenuItem,
            this.toolStripSeparator2,
            this.tumunuSecToolStripMenuItem});
        this.duzenToolStripMenuItem.Name = "duzenToolStripMenuItem";
        this.duzenToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
        this.duzenToolStripMenuItem.Text = "Düzen";

        // geriAlToolStripMenuItem
        this.geriAlToolStripMenuItem.Name = "geriAlToolStripMenuItem";
        this.geriAlToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.geriAlToolStripMenuItem.Text = "Geri Al";
        this.geriAlToolStripMenuItem.Click += new System.EventHandler(this.geriAlToolStripMenuItem_Click);
        
        // kesToolStripMenuItem
        this.kesToolStripMenuItem.Name = "kesToolStripMenuItem";
        this.kesToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kesToolStripMenuItem.Text = "Kes";
        this.kesToolStripMenuItem.Click += new System.EventHandler(this.kesToolStripMenuItem_Click);
        
        // kopyalaToolStripMenuItem
        this.kopyalaToolStripMenuItem.Name = "kopyalaToolStripMenuItem";
        this.kopyalaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kopyalaToolStripMenuItem.Text = "Kopyala";
        this.kopyalaToolStripMenuItem.Click += new System.EventHandler(this.kopyalaToolStripMenuItem_Click);
        
        // yapistirToolStripMenuItem
        this.yapistirToolStripMenuItem.Name = "yapistirToolStripMenuItem";
        this.yapistirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yapistirToolStripMenuItem.Text = "Yapıştır";
        this.yapistirToolStripMenuItem.Click += new System.EventHandler(this.yapistirToolStripMenuItem_Click);

        // toolStripSeparator2
        this.toolStripSeparator2.Name = "toolStripSeparator2";
        this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);

        // tumunuSecToolStripMenuItem
        this.tumunuSecToolStripMenuItem.Name = "tumunuSecToolStripMenuItem";
        this.tumunuSecToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.tumunuSecToolStripMenuItem.Text = "Tümünü Seç";
        this.tumunuSecToolStripMenuItem.Click += new System.EventHandler(this.tumunuSecToolStripMenuItem_Click);

        // bicimToolStripMenuItem
        this.bicimToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sozcukKaydirToolStripMenuItem,
            this.yaziTipiToolStripMenuItem});
        this.bicimToolStripMenuItem.Name = "bicimToolStripMenuItem";
        this.bicimToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
        this.bicimToolStripMenuItem.Text = "Biçim";
        
        // sozcukKaydirToolStripMenuItem
        this.sozcukKaydirToolStripMenuItem.CheckOnClick = true;
        this.sozcukKaydirToolStripMenuItem.Name = "sozcukKaydirToolStripMenuItem";
        this.sozcukKaydirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.sozcukKaydirToolStripMenuItem.Text = "Sözcük Kaydır";
        this.sozcukKaydirToolStripMenuItem.Click += new System.EventHandler(this.sozcukKaydirToolStripMenuItem_Click);

        // yaziTipiToolStripMenuItem
        this.yaziTipiToolStripMenuItem.Name = "yaziTipiToolStripMenuItem";
        this.yaziTipiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yaziTipiToolStripMenuItem.Text = "Yazı Tipi...";
        this.yaziTipiToolStripMenuItem.Click += new System.EventHandler(this.yaziTipiToolStripMenuItem_Click);

        // gorunumToolStripMenuItem
        this.gorunumToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.arkaPlanRengiToolStripMenuItem,
            this.yaziRengiToolStripMenuItem});
        this.gorunumToolStripMenuItem.Name = "gorunumToolStripMenuItem";
        this.gorunumToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
        this.gorunumToolStripMenuItem.Text = "Görünüm";

        // arkaPlanRengiToolStripMenuItem
        this.arkaPlanRengiToolStripMenuItem.Name = "arkaPlanRengiToolStripMenuItem";
        this.arkaPlanRengiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.arkaPlanRengiToolStripMenuItem.Text = "Arka Plan Rengi...";
        this.arkaPlanRengiToolStripMenuItem.Click += new System.EventHandler(this.arkaPlanRengiToolStripMenuItem_Click);

        // yaziRengiToolStripMenuItem
        this.yaziRengiToolStripMenuItem.Name = "yaziRengiToolStripMenuItem";
        this.yaziRengiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yaziRengiToolStripMenuItem.Text = "Yazı Rengi...";
        this.yaziRengiToolStripMenuItem.Click += new System.EventHandler(this.yaziRengiToolStripMenuItem_Click);

        // txtMetin
        this.txtMetin.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtMetin.Location = new System.Drawing.Point(0, 24);
        this.txtMetin.Multiline = true;
        this.txtMetin.Name = "txtMetin";
        this.txtMetin.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.txtMetin.WordWrap = false;
        this.txtMetin.Size = new System.Drawing.Size(800, 404);
        this.txtMetin.TabIndex = 1;
        this.txtMetin.TextChanged += new System.EventHandler(this.txtMetin_TextChanged);

        // statusStrip1
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum});
        this.statusStrip1.Location = new System.Drawing.Point(0, 428);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(800, 22);
        this.statusStrip1.TabIndex = 2;
        this.statusStrip1.Text = "statusStrip1";

        // lblDurum
        this.lblDurum.Name = "lblDurum";
        this.lblDurum.Size = new System.Drawing.Size(35, 17);
        this.lblDurum.Text = "Hazır";

        // Form1
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.txtMetin);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.Text = "Benim Not Defterim";
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yeniToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem acToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kaydetToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem cikisToolStripMenuItem;
    
    private System.Windows.Forms.ToolStripMenuItem duzenToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem geriAlToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kopyalaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yapistirToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripMenuItem tumunuSecToolStripMenuItem;
    
    private System.Windows.Forms.ToolStripMenuItem bicimToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem sozcukKaydirToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yaziTipiToolStripMenuItem;
    
    private System.Windows.Forms.ToolStripMenuItem gorunumToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem arkaPlanRengiToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yaziRengiToolStripMenuItem;

    private System.Windows.Forms.TextBox txtMetin;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.ColorDialog colorDialog1;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel lblDurum;
}
