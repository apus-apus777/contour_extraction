using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        int sposob=0;
        float[][,] matrix = new float[8][,]
        {
            new float[,] { {1,1,1}, {0,0,0}, {-1,-1,-1 } },
            new float[,] { {1,0,-1}, {1,0,-1}, {1,0,-1 } },
            new float[,] { {1,1.4F,1}, {0,0,0}, {-1,-1.4F, -1 } },
            new float[,] { {1,0,-1}, { 1.4F, 0, -1.4F }, {1,0,-1 } },
            new float[,] { {1,2,1}, {0,0,0}, {-1,-2, -1 } },
            new float[,] { {1,0,-1}, { 2, 0, -2 }, {1,0,-1 } },
            new float[,] { {1,10/3F,1}, {0,0,0}, {-1,-10/3F, -1 } },
            new float[,] { {1,0,-1}, { 10/3F, 0, -10/3F }, {1,0,-1 } }
        };
        Bitmap img, bwimg, cur;
        byte[, ,] tmp, tmpbw, res;
        public Form1()
        {
            InitializeComponent();
            openFileDialog1.Filter = "Jpeg files(*.jpg)|*.jpg|All files(*.*)|*.*";
            saveFileDialog1.Filter = "Bitmap files(*.bmp)|*.bmp|All files(*.*)|*.*";
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            // получаем выбранный файл
            string filename = openFileDialog1.FileName;
            pictureBox1.Image = Image.FromFile(filename);
            img = new Bitmap(pictureBox1.Image);
            tmp = BitmapToByteRgbQ(img);
            tmpbw = (byte[, ,])tmp.Clone();
            int s;
            for (int h = 0; h < tmp.GetLength(2); h++)
                for (int w = 0; w < tmp.GetLength(1); w++)
                {
                    s = (tmp[0, w, h] + tmp[1, w, h] + tmp[2, w, h]) / 3;
                    tmpbw[0, w, h] = (byte)s;
                    tmpbw[1, w, h] = (byte)s;
                    tmpbw[2, w, h] = (byte)s;
                }
            bwimg = ByteRgbQToBitmap(tmpbw);
            cur = img;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (cur != img) { pictureBox1.Image = Image.FromHbitmap(img.GetHbitmap()); cur = img; } else { pictureBox1.Image = Image.FromHbitmap(bwimg.GetHbitmap()); cur = bwimg; }
            }
            catch 
            {
                // bad image
            }
            }

        private void button4_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            pictureBox2.Image.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
        }

        public unsafe static byte[, ,] BitmapToByteRgbQ(Bitmap bmp)
        {
            int width = bmp.Width,
                height = bmp.Height;
            byte[, ,] res = new byte[3, height, width];
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb);
            try
            {
                byte* curpos;
                fixed (byte* _res = res)
                {
                    byte* _r = _res, _g = _res + width * height, _b = _res + 2 * width * height;
                    for (int h = 0; h < height; h++)
                    {
                        curpos = ((byte*)bd.Scan0) + h * bd.Stride;
                        for (int w = 0; w < width; w++)
                        {
                            *_b = *(curpos++); ++_b;
                            *_g = *(curpos++); ++_g;
                            *_r = *(curpos++); ++_r;
                        }
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
            }
            return res;
        }


        public unsafe static Bitmap ByteRgbQToBitmap(byte[, ,] res)
        {
            int width = res.GetLength(2),
                height = res.GetLength(1);
            Bitmap bmp = new Bitmap(width, height);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);
            try
            {
                byte* curpos;
                fixed (byte* _res = res)
                {
                    byte* _r = _res, _g = _res + width * height, _b = _res + 2 * width * height;
                    for (int h = 0; h < height; h++)
                    {
                        curpos = ((byte*)bd.Scan0) + h * bd.Stride;
                        for (int w = 0; w < width; w++)
                        {
                              *(curpos++)=*_b; ++_b;
                              *(curpos++)=*_g; ++_g;
                              *(curpos++)=*_r; ++_r;
                        }
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
            }
            return bmp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                float[, ,] g1 = new float[3, img.Height, img.Width];
                float[, ,] g2 = new float[3, img.Height, img.Width];
                res = new byte[3, img.Height, img.Width];
                Bitmap timg;
                float s;
                int ii, jj;
                for (int h = 1; h < img.Height - 1; h++)
                {
                    for (int w = 1; w < img.Width - 1; w++)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            s = 0;
                            g1[i, h, w] = 0;
                            for (ii = 0; ii < 3; ii++) for (jj = 0; jj < 3; jj++) //градиент по горизонтали
                                    {
                                        g1[i, h, w] += matrix[sposob][ii, jj] * ((cur == img)?tmp[i, h - 1 + ii, w - 1 + jj]: tmpbw[i, h - 1 + ii, w - 1 + jj]);
                                        s += Math.Abs(matrix[sposob][ii, jj]);
                                    } 
                            g1[i, h, w] = g1[i, h, w] / s;
                            s = 0;
                            g2[i, h, w] = 0;
                            for (ii = 0; ii < 3; ii++) for (jj = 0; jj < 3; jj++) //градиент по вертикали
                                    { 
                                        g2[i, h, w] += matrix[sposob + 1][ii, jj] * ((cur == img)?tmp[i, h - 1 + ii, w - 1 + jj]: tmpbw[i, h - 1 + ii, w - 1 + jj]); 
                                        s += Math.Abs(matrix[sposob + 1][ii, jj]); 
                                    }
                            g2[i, h, w] = g2[i, h, w] / s;
                            res[i, h, w] = (byte)Math.Sqrt(g1[i, h, w] * g1[i, h, w] + g2[i, h, w] * g2[i, h, w]); //считаем общий градиент по теореме пифагора
                            if (checkBox1.Checked) if (res[i, h, w] >= numericUpDown1.Value) res[i, h, w] = 255; else res[i, h, w] = 0; //бинаризуем результат, если нужно
                        }
                    }
                }

                timg = ByteRgbQToBitmap(res);
                pictureBox2.Image = Image.FromHbitmap(timg.GetHbitmap());
            }
            catch
            {
                // bad image
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            sposob = comboBox1.SelectedIndex << 1 ;
        }

    }
}
