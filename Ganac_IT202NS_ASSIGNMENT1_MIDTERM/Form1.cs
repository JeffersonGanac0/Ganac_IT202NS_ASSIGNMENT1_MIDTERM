using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ganac_IT202NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Variables for prelim scores
            double PrelimAss1, PrelimAss2, PrelimRecit1, Prelimrecit2,PrelimSW1, PrelimSW2,
                  prelimLab1,PrelimLab2,PrelimLab3,PrelimLab4,
                  PrelimQ1,PrelimQ2,PrelimQ3,Prelimexam_Lab1, 
                  Prelimexam_Lab2,PrelimExamine,PrelimFinal_score;
            //Variables for Midterms scores
            double MidAss1, MidAss2, MidRecit1, Midrecit2, MidSW1, MidSW2,
                  MidLab1, MidmLab2, MidLab3, MidLab4, MidQ1, MidQ2, MidQ3,
                  Midexam_Lab1, Midexam_Lab2, MidExamine, MidFinal_score;
            //Variables for Finals scores
            double FinalAss1, FinalAss2, FinaRecit1, Finarecit2, FinaSW1, FinaSW2,
                 FinaLab1, FinaLab2, FinaLab3, FinaLab4, FinaQ1, FinaQ2, FinaQ3,
                  Finaexam_Lab1, Finaexam_Lab2, FinaExamine, Fina_Final_score;
            //Variables for max Scores in prelim, midterm and finals
            //For prelims
            double MaxPrelimAss1, MaxPrelimAss2, MaxPrelimRecit1, MaxPrelimrecit2, MaxPrelimSW1, MaxPrelimSW2;
            //For midterms
            double MaxMidAss1, MaxMidAss2, MaxMidRecit1, MaxMidrecit2, MaxMidSW1, MaxMidSW2;
            //For finals
            double MaxFinalAss1, MaxFinalAss2, MaxFinaRecit1, MaxFinarecit2, MaxFinaSW1, MaxFinaSW2;
            //Tryparse for Prelim Scores
            
           
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtPassign1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
           {
                e.Handled = true;
            }
        }

        private void txtPassign2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrecit1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrecit2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPsw1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPsw2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPquiz1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPquiz2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPquiz3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlab1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlab2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlab3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlab4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlabExam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPlabExam2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPexam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMassign1_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void txtMassign1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMassign2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMassign2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMrecit1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMrecit2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMsw1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMsw2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMquiz1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMquiz2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMquiz3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox18_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMlab1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMlab2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMlab3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMlab4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMlabExam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFassign1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFassign1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFassign2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFrecit1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFrecit2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFsw1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFsw2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFquiz1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFquiz2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFquiz3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFlab1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFlab2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFlab3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtFlab4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtManuscript_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtpresentation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox33_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox20_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox19_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox16_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox15_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearTextBoxes(this);
        }

        private void btncompute_Click(object sender, EventArgs e)
        {
            try
            {
                // PRELIM
                // Class Performance (6 items)
                double pAssign1 = ParseDouble(txtPassign1, "Prelim Assignment 1");
                double pAssign1Total = ParseDoubleOrDefault(txtPtotalscores1, 100);
                double pAssign2 = ParseDouble(txtPassign2, "Prelim Assignment 2");
                double pAssign2Total = ParseDoubleOrDefault(txtPtotalscores2, 100);
                double pRecit1 = ParseDouble(txtPrecit1, "Prelim Recitation 1");
                double pRecit1Total = ParseDoubleOrDefault(txtPtotalRecit1, 100);
                double pRecit2 = ParseDouble(txtPrecit2, "Prelim Recitation 2");
                double pRecit2Total = ParseDoubleOrDefault(txtPtotalRecit2, 100);
                double pSW1 = ParseDouble(txtPsw1, "Prelim Seatwork 1");
                double pSW1Total = ParseDoubleOrDefault(txttotalpSW1, 100);
                double pSW2 = ParseDouble(txtPsw2, "Prelim Seatwork 2");
                double pSW2Total = ParseDoubleOrDefault(txttotalpSW2, 100);

                double[] pClassScores = new double[6];
                pClassScores[0] = ComputePercentage(pAssign1, pAssign1Total);
                pClassScores[1] = ComputePercentage(pAssign2, pAssign2Total);
                pClassScores[2] = ComputePercentage(pRecit1, pRecit1Total);
                pClassScores[3] = ComputePercentage(pRecit2, pRecit2Total);
                pClassScores[4] = ComputePercentage(pSW1, pSW1Total);
                pClassScores[5] = ComputePercentage(pSW2, pSW2Total);

                double pClassPerformance = Average(pClassScores);

                // Laboratory Exercise (4 labs)
                double pLab1 = ParseDoubleOrDefault(txtPlab1, 0);
                double pLab2 = ParseDoubleOrDefault(txtPlab2, 0);
                double pLab3 = ParseDoubleOrDefault(txtPlab3, 0);
                double pLab4 = ParseDoubleOrDefault(txtPlab4, 0);
                double pLab1Pct = ComputePercentage(pLab1, 100);
                double pLab2Pct = ComputePercentage(pLab2, 100);
                double pLab3Pct = ComputePercentage(pLab3, 100);
                double pLab4Pct = ComputePercentage(pLab4, 100);
                double pLabExercise = Average(new double[] { pLab1Pct, pLab2Pct, pLab3Pct, pLab4Pct });

                // Quizzes (3)
                double pQ1 = ParseDoubleOrDefault(txtPquiz1, 0);
                double pQ2 = ParseDoubleOrDefault(txtPquiz2, 0);
                double pQ3 = ParseDoubleOrDefault(txtPquiz3, 0);
                double pQ1Pct = ComputePercentage(pQ1, 100);
                double pQ2Pct = ComputePercentage(pQ2, 100);
                double pQ3Pct = ComputePercentage(pQ3, 100);
                double pQuizzes = Average(new double[] { pQ1Pct, pQ2Pct, pQ3Pct });

                // Lab Exam (2)
                double pLabExam1 = ParseDoubleOrDefault(txtPlabExam1, 0);
                double pLabExam2 = ParseDoubleOrDefault(txtPlabExam2, 0);
                double pLabExam1Pct = ComputePercentage(pLabExam1, 100);
                double pLabExam2Pct = ComputePercentage(pLabExam2, 100);
                double pLabExam = Average(new double[] { pLabExam1Pct, pLabExam2Pct });

                // Written Exam
                double pWritten = ComputePercentage(ParseDoubleOrDefault(txtPexam, 0), 100);

                double prelim = (pClassPerformance * 0.10) + (pLabExercise * 0.10) + (pQuizzes * 0.20) + (pLabExam * 0.20) + (pWritten * 0.40);
                txtPFinalScore.Text = prelim.ToString("F2");

                // MIDTERM - same structure
                double mAssign1 = ParseDouble(txtMassign1, "Midterm Assignment 1");
                double mAssign1Total = 100.0;
                double mAssign2 = ParseDouble(txtMassign2, "Midterm Assignment 2");
                double mAssign2Total = 100.0;
                double mRecit1 = ParseDouble(txtMrecit1, "Midterm Recitation 1");
                double mRecit1Total = ParseDoubleOrDefault(txtMtotalRecit1, 100);
                double mRecit2 = ParseDouble(txtMrecit2, "Midterm Recitation 2");
                double mRecit2Total = ParseDoubleOrDefault(txtMtotalRecit2, 100);
                double mSW1 = ParseDouble(txtMsw1, "Midterm Seatwork 1");
                double mSW1Total = ParseDoubleOrDefault(txttotalmSW1, 100);
                double mSW2 = ParseDouble(txtMsw2, "Midterm Seatwork 2");
                double mSW2Total = ParseDoubleOrDefault(txttotalmSW2, 100);

                double[] mClassScores = new double[6];
                mClassScores[0] = ComputePercentage(mAssign1, mAssign1Total);
                mClassScores[1] = ComputePercentage(mAssign2, mAssign2Total);
                mClassScores[2] = ComputePercentage(mRecit1, mRecit1Total);
                mClassScores[3] = ComputePercentage(mRecit2, mRecit2Total);
                mClassScores[4] = ComputePercentage(mSW1, mSW1Total);
                mClassScores[5] = ComputePercentage(mSW2, mSW2Total);
                double mClassPerformance = Average(mClassScores);

                double mLab1 = ParseDoubleOrDefault(txtMlab1, 0);
                double mLab2 = ParseDoubleOrDefault(txtMlab2, 0);
                double mLab3 = ParseDoubleOrDefault(txtMlab3, 0);
                double mLab4 = ParseDoubleOrDefault(txtMlab4, 0);
                double mLabExam1 = ParseDoubleOrDefault(txtMlabExam1, 0);
                double mLabExam2 = ParseDoubleOrDefault(textBox1, 0);
                double mLabExercise = Average(new double[] { ComputePercentage(mLab1, 100), ComputePercentage(mLab2, 100), ComputePercentage(mLab3, 100), ComputePercentage(mLab4, 100) });
                double mQuizzes = Average(new double[] { ComputePercentage(ParseDoubleOrDefault(txtMquiz1, 0), 100), ComputePercentage(ParseDoubleOrDefault(txtMquiz2, 0), 100), ComputePercentage(ParseDoubleOrDefault(txtMquiz3, 0), 100) });
                double mLabExam = Average(new double[] { ComputePercentage(mLabExam1, 100), ComputePercentage(mLabExam2, 100) });
                double mWritten = ComputePercentage(ParseDoubleOrDefault(textBox18, 0), 100);

                double midterm = (mClassPerformance * 0.10) + (mLabExercise * 0.10) + (mQuizzes * 0.20) + (mLabExam * 0.20) + (mWritten * 0.40);
                txtMFinalScore.Text = midterm.ToString("F2");

                // FINALS
                double fAssign1 = ParseDouble(txtFassign1, "Final Assignment 1");
                double fAssign1Total = ParseDoubleOrDefault(txtFtotalscores1, 100);
                double fAssign2 = ParseDouble(txtFassign2, "Final Assignment 2");
                double fAssign2Total = ParseDoubleOrDefault(txtFtotalscores2, 100);
                double fRecit1 = ParseDouble(txtFrecit1, "Final Recitation 1");
                double fRecit1Total = ParseDoubleOrDefault(txtFtotalRecit1, 100);
                double fRecit2 = ParseDouble(txtFrecit2, "Final Recitation 2");
                double fRecit2Total = ParseDoubleOrDefault(txtFtotalRecit2, 100);
                double fSW1 = ParseDouble(txtFsw1, "Final Seatwork 1");
                double fSW1Total = ParseDoubleOrDefault(txttotalfSW1, 100);
                double fSW2 = ParseDouble(txtFsw2, "Final Seatwork 2");
                double fSW2Total = ParseDoubleOrDefault(txttotalfSW2, 100);

                double[] fClassScores = new double[6];
                fClassScores[0] = ComputePercentage(fAssign1, fAssign1Total);
                fClassScores[1] = ComputePercentage(fAssign2, fAssign2Total);
                fClassScores[2] = ComputePercentage(fRecit1, fRecit1Total);
                fClassScores[3] = ComputePercentage(fRecit2, fRecit2Total);
                fClassScores[4] = ComputePercentage(fSW1, fSW1Total);
                fClassScores[5] = ComputePercentage(fSW2, fSW2Total);
                double fClassPerformance = Average(fClassScores);

                double fLab1 = ParseDoubleOrDefault(txtFlab1, 0);
                double fLab2 = ParseDoubleOrDefault(txtFlab2, 0);
                double fLab3 = ParseDoubleOrDefault(txtFlab3, 0);
                double fLab4 = ParseDoubleOrDefault(txtFlab4, 0);
                double fLabExercise = Average(new double[] { ComputePercentage(fLab1, 100), ComputePercentage(fLab2, 100), ComputePercentage(fLab3, 100), ComputePercentage(fLab4, 100) });

                double fQuizzes = Average(new double[] { ComputePercentage(ParseDoubleOrDefault(txtFquiz1, 0), 100), ComputePercentage(ParseDoubleOrDefault(txtFquiz2, 0), 100), ComputePercentage(ParseDoubleOrDefault(txtFquiz3, 0), 100) });

                double fProjectManuscript = ComputePercentage(ParseDoubleOrDefault(txtManuscript, 0), 100);
                double fProjectPresentation = ComputePercentage(ParseDoubleOrDefault(txtpresentation, 0), 100);
                double fFinalProject = Average(new double[] { fProjectManuscript, fProjectPresentation });

                double fWritten = ComputePercentage(ParseDoubleOrDefault(textBox33, 0), 100);

                double finals = (fClassPerformance * 0.05) + (fLabExercise * 0.10) + (fQuizzes * 0.20) + (fFinalProject * 0.25) + (fWritten * 0.40);
                txtFfinalscore.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalOutput.Text = finalGrade.ToString("F2");
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter valid numeric values. " + ex.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show("Total score cannot be zero. " + ex.Message, "Divide By Zero", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.Text = string.Empty;
                }
                else if (c.HasChildren)
                {
                    ClearTextBoxes(c);
                }
            }
        }

        // Helper: parse text box value with validation
        private double ParseDouble(TextBox tb, string fieldName)
        {
            if (tb == null) throw new ArgumentException(fieldName + " control is missing.");
            if (string.IsNullOrWhiteSpace(tb.Text)) throw new FormatException(fieldName + " is empty.");
            double v;
            if (!double.TryParse(tb.Text, out v)) throw new FormatException(fieldName + " is not a valid number.");
            if (v < 0) throw new ArgumentException(fieldName + " must not be negative.");
            return v;
        }

        // Parse but return default when empty
        private double ParseDoubleOrDefault(TextBox tb, double defaultValue)
        {
            if (tb == null) return defaultValue;
            if (string.IsNullOrWhiteSpace(tb.Text)) return defaultValue;
            double v;
            if (!double.TryParse(tb.Text, out v)) throw new FormatException(tb.Name + " is not a valid number.");
            if (v < 0) throw new ArgumentException(tb.Name + " must not be negative.");
            return v;
        }

        // Compute per-assessment percentage: (score/total)*60 + 40
        private double ComputePercentage(double score, double total)
        {
            if (total == 0) throw new DivideByZeroException("Total cannot be zero.");
            if (score > total) throw new ArgumentException("Score cannot be greater than Total.");
            return (score / total) * 60.0 + 40.0;
        }

        private double Average(double[] arr)
        {
            if (arr == null || arr.Length == 0) return 0.0;
            double sum = 0.0;
            for (int i = 0; i < arr.Length; i++) sum += arr[i];
            return sum / arr.Length;
        }
    }
}
