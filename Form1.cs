using System;
using System.IO;
using System.Windows.Forms;

namespace NotDefteri;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.Clear();
    }

    private void acToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog acPenceresi = new OpenFileDialog())
        {
            acPenceresi.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            acPenceresi.Title = "Bir metin dosyası aç";

            if (acPenceresi.ShowDialog() == DialogResult.OK)
            {
                txtMetin.Text = File.ReadAllText(acPenceresi.FileName);
            }
        }
    }

    private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using (SaveFileDialog kaydetPenceresi = new SaveFileDialog())
        {
            kaydetPenceresi.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            kaydetPenceresi.Title = "Metin dosyasını kaydet";

            if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(kaydetPenceresi.FileName, txtMetin.Text);
            }
        }
    }

    private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void kesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.Cut();
    }

    private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.Copy();
    }

    private void yapistirToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.Paste();
    }

    private void geriAlToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.Undo();
    }

    private void tumunuSecToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.SelectAll();
    }

    private void yaziTipiToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (fontDialog1.ShowDialog() == DialogResult.OK)
        {
            txtMetin.Font = fontDialog1.Font;
        }
    }

    private void sozcukKaydirToolStripMenuItem_Click(object sender, EventArgs e)
    {
        txtMetin.WordWrap = sozcukKaydirToolStripMenuItem.Checked;
    }

    private void arkaPlanRengiToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (colorDialog1.ShowDialog() == DialogResult.OK)
        {
            txtMetin.BackColor = colorDialog1.Color;
        }
    }

    private void yaziRengiToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (colorDialog1.ShowDialog() == DialogResult.OK)
        {
            txtMetin.ForeColor = colorDialog1.Color;
        }
    }

    private void txtMetin_TextChanged(object sender, EventArgs e)
    {
        lblDurum.Text = $"Karakter: {txtMetin.Text.Length}";
    }
}
