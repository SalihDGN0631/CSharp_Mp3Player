using System;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using NAudio.Wave;
using System.IO;
using Google.Apis.YouTube.v3;
using System.Media;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        static string SourceFolder = "Musics";
        System.IO.DirectoryInfo dir = new System.IO.DirectoryInfo(SourceFolder);
        WMPLib.WindowsMediaPlayer SPlayer = new WMPLib.WindowsMediaPlayer();
        string SelectedFileName = String.Empty;
        bool Loop = false;
        int pos;
        string FileSupport = ".mp3";
        
        
        
        
        //public void CheckFiles()
        //{
        //    if (!File.Exists("Saves"))
        //    {
                

        //    }
        //    if (!File.Exists("Saves/LastFolder.data") && File.Exists("Saves"))
        //    {
        //        File.Create("LastFolder.data");
        //        File.Move("LastFolder.data","Saves");
        //    }
            

        //}
        public void SetSourceFolder()
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.ShowNewFolderButton = true;
            folderBrowserDialog.ShowDialog();
            SourceFolder = folderBrowserDialog.SelectedPath;
            dir = new System.IO.DirectoryInfo(SourceFolder);
            listBox1.Items.Clear();

        }
        public void ScanSourceFolder()
        {
            if (SourceFolder == string.Empty)
            {
                MessageBox.Show("Lütfen bir kaynak klasör seçin","Hata",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                pictureBox1.Enabled = true;
                int DirCount = dir.GetFiles().Count();

                for (int index = 1; index < DirCount; index++)
                {
                    if (dir.GetFiles()[index].Name.EndsWith(FileSupport))
                    {
                        if (FileSupport == ".mp3")
                        {
                            listBox1.Items.Add(dir.GetFiles()[index].Name);
                        }
                        else if (FileSupport == ".wav")
                        {
                            listBox1.Items.Add(dir.GetFiles()[index].Name);
                        }
                        
                        
                    }
                    else
                    {
                        continue;

                    }

                }
                
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //CheckFiles();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetSourceFolder();
            ScanSourceFolder();
            timer2.Stop();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SPlayer.controls.stop();
            
            SelectedFileName = listBox1.SelectedItem.ToString();
            if (FileSupport == ".mp3")
            {
                SPlayer.URL = SourceFolder + "/" + SelectedFileName;
                SPlayer.controls.stop();
                timer1.Start();
                AudioFileReader FReader = new AudioFileReader(SourceFolder + "/" + SelectedFileName);
                FileLong.Text = (int)FReader.TotalTime.TotalMinutes + ":" + (int)FReader.TotalTime.Seconds;
                trackBar1.Maximum = (int)FReader.TotalTime.TotalSeconds;
                trackBar1.Value = 0;
                label2.Text = "0:00";
                timer2.Start();
                pos = 0;
            }
            else if (FileSupport == ".wav")
            {
                SoundPlayer WavSPlayer = new SoundPlayer(SourceFolder+"/"+SelectedFileName);
                
                WavSPlayer.Play();
            }

            
           
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            
            
            SPlayer.URL = SourceFolder+"/"+SelectedFileName;
            SPlayer.controls.play();
            SPlayer.controls.currentPosition = pos;
            timer1.Start();
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = SPlayer.controls.currentPositionString;
            trackBar1.Value = (int)SPlayer.controls.currentPosition;
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            pos = (int)SPlayer.controls.currentPosition;
            SPlayer.controls.pause();
            timer1.Stop();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SPlayer.controls.currentPosition += 5;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SPlayer.controls.currentPosition -= 5;

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            SPlayer.controls.currentPosition = trackBar1.Value;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                Loop = true;
            }
            else
            {
                Loop = false;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Mp3FileReader FReader = new Mp3FileReader(SourceFolder + "/" + SelectedFileName);
            if (Loop == true && trackBar1.Value == (int)FReader.TotalTime.TotalSeconds - 1)
            {
                SPlayer.controls.currentPosition = 0;
            }
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
         
        }

        private void selectSourceFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSourceFolder();
            ScanSourceFolder();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                //textBox1.Visible = true;
                //button4.Visible = true;
                
                
                checkBox2.Checked = false;

            }
            else
            {
                textBox1.Visible = false;
                button4.Visible = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string Search = textBox1.Text;
            
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            FileSupport = comboBox1.SelectedText;

        }
    }
}
