using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Laborator_Criptografie
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAlgorithm.Items.AddRange(new object[] { "DES", "TripleDES", "AES", "Rijndael", "RC2" });
            cmbAlgorithm.SelectedIndex = 0;

            cmbMode.Items.AddRange(new object[] { "ECB", "CBC", "OFB", "CFB", "CTS" });
            cmbMode.SelectedIndex = 0;

            cmbPadding.Items.AddRange(new object[] { "None", "PKCS7", "Zeros", "ANSIX923", "ISO10126" });
            cmbPadding.SelectedIndex = 0;
        }
        private void btnBrowseInput_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
                txtInputFile.Text = ofd.FileName;
        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK)
                txtOutputFile.Text = sfd.FileName;
        }

        private void bntEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtInputFile.Text == "" || txtOutputFile.Text == "")
                {
                    MessageBox.Show("Selecteaza fisierele de input si output!");
                    return;
                }
                ProceseazaFisier(true);
                MessageBox.Show("Criptare reusita!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la criptare: " + ex.Message);
            }
        }

        private void bntDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtInputFile.Text == "" || txtOutputFile.Text == "")
                {
                    MessageBox.Show("Selecteaza fisierele de input si output!");
                    return;
                }
                ProceseazaFisier(false);
                MessageBox.Show("Decriptare reusita!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la decriptare: " + ex.Message);
            }
        }
        private void ProceseazaFisier(bool encrypt)
        {
            byte[] key = ParseBytes(txtKey.Text);
            byte[] iv = ParseBytes(txtIV.Text);
            byte[] input = File.ReadAllBytes(txtInputFile.Text);

            string algName = cmbAlgorithm.SelectedItem.ToString();
            string modeName = cmbMode.SelectedItem.ToString();
            string padName = cmbPadding.SelectedItem.ToString();

            byte[] output;

            // Modurile OFB si CTS nu sunt suportate direct de  .NET
            if (modeName == "OFB")
            {
                output = OFB(input, key, iv, algName);
            }
            else if (modeName == "CTS")
            {
                output = CTS(input, key, iv, algName, encrypt);
            }
            else
            {
                output = Standard(input, key, iv, algName, modeName, padName, encrypt);
            }

            File.WriteAllBytes(txtOutputFile.Text, output);
        }
        private byte[] Standard(byte[] data, byte[] key, byte[] iv,
           string algName, string modeName, string padName, bool encrypt)
        {
            using (SymmetricAlgorithm alg = CreeazaAlgoritm(algName))
            {
                alg.Key = key;
                alg.IV = iv;
                alg.Mode = ParseMode(modeName);
                alg.Padding = ParsePadding(padName);

                if (modeName == "CFB")
                    alg.FeedbackSize = 8; // CFB8

                using (MemoryStream ms = new MemoryStream())
                {
                    ICryptoTransform tr = encrypt ? alg.CreateEncryptor() : alg.CreateDecryptor();
                    using (CryptoStream cs = new CryptoStream(ms, tr, CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                    }
                    return ms.ToArray();
                }
            }
        }

        private byte[] OFB(byte[] data, byte[] key, byte[] iv, string algName)
        {
            using (SymmetricAlgorithm alg = CreeazaAlgoritm(algName))
            {
                alg.Key = key;
                alg.Mode = CipherMode.ECB;
                alg.Padding = PaddingMode.None;

                int blockBytes = alg.BlockSize / 8;
                byte[] output = new byte[data.Length];
                byte[] feedback = new byte[blockBytes];
                Array.Copy(iv, feedback, Math.Min(iv.Length, blockBytes));

                for (int i = 0; i < data.Length; i += blockBytes)
                {
                    byte[] keystream = new byte[blockBytes];
                    using (ICryptoTransform enc = alg.CreateEncryptor())
                    {
                        enc.TransformBlock(feedback, 0, blockBytes, keystream, 0);
                    }

                    int len = Math.Min(blockBytes, data.Length - i);
                    for (int j = 0; j < len; j++)
                        output[i + j] = (byte)(data[i + j] ^ keystream[j]);

                    Array.Copy(keystream, feedback, blockBytes);
                }
                return output;
            }
        }

        private byte[] CTS(byte[] data, byte[] key, byte[] iv, string algName, bool encrypt)
        {
            IBlockCipher engine = CreeazaBouncyEngine(algName);
            CtsBlockCipher cts = new CtsBlockCipher(new CbcBlockCipher(engine));

            ICipherParameters param = new ParametersWithIV(new KeyParameter(key), iv);
            cts.Init(encrypt, param);

            byte[] output = new byte[cts.GetOutputSize(data.Length)];
            int len = cts.ProcessBytes(data, 0, data.Length, output, 0);
            len += cts.DoFinal(output, len);

            if (len < output.Length)
            {
                byte[] result = new byte[len];
                Array.Copy(output, result, len);
                return result;
            }
            return output;
        }

        private IBlockCipher CreeazaBouncyEngine(string algName)
        {
            switch (algName)
            {
                case "DES": return new DesEngine();
                case "TripleDES": return new DesEdeEngine();
                case "AES":
                case "Rijndael": return new AesEngine();
                case "RC2": return new RC2Engine();
                default: throw new ArgumentException("Algoritm necunoscut: " + algName);
            }
        }

        private SymmetricAlgorithm CreeazaAlgoritm(string algName)
        {
            switch (algName)
            {
                case "DES": return new DESCryptoServiceProvider();
                case "TripleDES": return new TripleDESCryptoServiceProvider();
                case "AES": return new AesCryptoServiceProvider();
                case "Rijndael": return new RijndaelManaged();
                case "RC2": return new RC2CryptoServiceProvider();
                default: throw new ArgumentException("Algoritm necunoscut: " + algName);
            }
        }

        private CipherMode ParseMode(string modeName)
        {
            switch (modeName)
            {
                case "ECB": return CipherMode.ECB;
                case "CBC": return CipherMode.CBC;
                case "CFB": return CipherMode.CFB;
                default: throw new ArgumentException("Mod necunoscut: " + modeName);
            }
        }

        private PaddingMode ParsePadding(string padName)
        {
            switch (padName)
            {
                case "None": return PaddingMode.None;
                case "PKCS7": return PaddingMode.PKCS7;
                case "Zeros": return PaddingMode.Zeros;
                case "ANSIX923": return PaddingMode.ANSIX923;
                case "ISO10126": return PaddingMode.ISO10126;
                default: throw new ArgumentException("Padding necunoscut: " + padName);
            }
        }


        private byte[] ParseBytes(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return new byte[0];

            string[] parts = s.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            byte[] result = new byte[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                if (p.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    result[i] = Convert.ToByte(p.Substring(2), 16);
                else
                    result[i] = Convert.ToByte(p, 10);
            }
            return result;
        }

    }
}
