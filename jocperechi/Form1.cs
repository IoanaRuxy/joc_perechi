using System.Timers;
using System.Threading;

namespace jocperechi
{
    public partial class Form1 : Form
    {
        List<string> imagePaths = new List<string>()
        {
                    "C:\\Users\\georg\\Desktop\\imagini\\1.jpg",
                    "C:\\Users\\georg\\Desktop\\imagini\\2.jpg",
                    "C:\\Users\\georg\\Desktop\\imagini\\3.jpg",
                    "C:\\Users\\georg\\Desktop\\imagini\\4.jpg",
                    "C:\\Users\\georg\\Desktop\\imagini\\5.jpg",
                    "C:\\Users\\georg\\Desktop\\imagini\\6.jpg"

        };

        private List<PictureBox> pictureboxes;
        private List<PictureBox> selectedboxes;

        public Form1()
        {
            InitializeComponent(); 
            selectedboxes = new List<PictureBox>();
            this.pictureboxes = new List<PictureBox>()
            {
                pictureBox1,
                pictureBox2,
                pictureBox3,
                pictureBox4,
                pictureBox5,
                pictureBox6,
                pictureBox7,
                pictureBox8,
                pictureBox9,
                pictureBox10,
                pictureBox11,
                pictureBox12

            };
            MessageBox.Show(pictureboxes.Count.ToString());
        }

        private async void pictureBox1_Click(object sender, EventArgs e)
        {
            /*            pictureBox1.Image = null;
                        pictureBox1.Refresh();

                        for (int i = 0; i < pictureboxes.Count; i++)
                        {
                            if (i == 0) continue;

                            if (pictureboxes[0].Image != pictureboxes[i].Image && pictureboxes[i].Image != null)
                            {
                                pictureboxes[0].Refresh();
                                pictureboxes[i-1].Refresh();
                                await Task.Delay(3000);
                                pictureBox1.Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                                pictureboxes[i].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                            }
                        }

                        int numarclic = 0;
                        //while(numarclic<2)
                        //if(Click!=null) 
                        //    numarclic=numarclic+1;                
            */
            
            // Intoarce cartea
            pictureBox1.Image = null;
            pictureBox1.Refresh();


            selectedboxes.Add(pictureBox1);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].BackgroundImage != selectedboxes[1].BackgroundImage)
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
            }

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Image = null;
            pictureBox3.Refresh();

            selectedboxes.Add(pictureBox3);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            pictureBox4.Image = null;
            pictureBox4.Refresh();

            selectedboxes.Add(pictureBox4);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = null;
            pictureBox5.Refresh();

            selectedboxes.Add(pictureBox5);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            pictureBox6.Image = null;
            pictureBox6.Refresh();

            selectedboxes.Add(pictureBox6);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            pictureBox7.Image = null;
            pictureBox7.Refresh();

            selectedboxes.Add(pictureBox7);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            pictureBox8.Image = null;
            pictureBox8.Refresh();

            selectedboxes.Add(pictureBox8);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pictureBox9.Image = null;
            pictureBox9.Refresh();

            selectedboxes.Add(pictureBox9);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            pictureBox10.Image = null;
            pictureBox10.Refresh();

            selectedboxes.Add(pictureBox10);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            pictureBox11.Image = null;
            pictureBox11.Refresh();

            selectedboxes.Add(pictureBox11);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            pictureBox12.Image = null;
            pictureBox12.Refresh();

            selectedboxes.Add(pictureBox12);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[0].Refresh();
                    selectedboxes[1].Refresh();
                }
                selectedboxes.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            pictureBox7.Visible = true;
            pictureBox8.Visible = true;
            pictureBox9.Visible = true;
            pictureBox10.Visible = true;
            pictureBox11.Visible = true;
            pictureBox12.Visible = true;

            List<PictureBox> boxes = new List<PictureBox>()
            {
                pictureBox1,
                pictureBox2,
                pictureBox3,
                pictureBox4,
                pictureBox5,
                pictureBox6,
                pictureBox7,
                pictureBox8,
                pictureBox9,
                pictureBox10,
                pictureBox11,
                pictureBox12

            };

            // Step 1: Duplicate each image path (to make pairs)
            List<string> pathsToAssign = new List<string>();
            foreach (string path in imagePaths)
            {
                pathsToAssign.Add(path);
                pathsToAssign.Add(path); // now we have 12 paths (6 pairs)
            }

            // Step 2: Shuffle the image paths
            Random rnd = new Random();
            for (int i = 0; i < pathsToAssign.Count; i++)
            {
                int j = rnd.Next(pathsToAssign.Count);
                string temp = pathsToAssign[i];
                pathsToAssign[i] = pathsToAssign[j];
                pathsToAssign[j] = temp;
            }

            // Step 3: Assign images to PictureBoxes
            for (int i = 0; i < boxes.Count; i++)
            {
                Bitmap img = new Bitmap(Image.FromFile(pathsToAssign[i]), new Size(boxes[i].Width, boxes[i].Height));
                boxes[i].Tag = pathsToAssign[i];
                boxes[i].BackgroundImage = img;
                boxes[i].BackgroundImageLayout = ImageLayout.Stretch;
            }


        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            /*            pictureBox2.Image = null;
                        for (int i = 1; i < pictureboxes.Count; i++)
                        {
                            if (pictureboxes[1].Image != pictureboxes[i].Image)
                            {
                                pictureboxes[1].Refresh();
                                pictureboxes[i].Refresh();
                                await Task.Delay(3000);
                                pictureBox1.Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                                pictureboxes[i].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                            }                
                        }*/

            pictureBox2.Image = null;
            pictureBox2.Refresh();


            selectedboxes.Add(pictureBox2);
            if (selectedboxes.Count == 2)
            {
                if (selectedboxes[0].Tag?.ToString() != selectedboxes[1].Tag?.ToString())
                {
                    selectedboxes[0].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");
                    selectedboxes[1].Image = Image.FromFile("C:\\Users\\georg\\Desktop\\imagini\\background.jpg");

                    Thread.Sleep(3000);
                    selectedboxes[1].Refresh();
                    selectedboxes[0].Refresh();
                } else
                {
                }
                selectedboxes.Clear();
            }
        }
    }
}