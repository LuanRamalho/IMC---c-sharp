using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

namespace CalculadoraIMC
{
    public partial class Form1 : Form
    {
        // Componentes da interface
        private Label lblTitulo, lblPeso, lblAltura, lblResultado, lblStatus;
        private TextBox txtPeso, txtAltura;
        private Button btnCalcular;
        private Panel panelHeader;

        public Form1()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Configurações da Janela Principal
            this.Text = "Super IMC Pro";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Painel de Cabeçalho Colorido
            panelHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(63, 81, 181) };
            lblTitulo = new Label { 
                Text = "CALCULADORA IMC", 
                ForeColor = Color.White, 
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            panelHeader.Controls.Add(lblTitulo);

            // Labels e Inputs
            lblPeso = new Label { Text = "Peso (kg):", Location = new Point(50, 110), Font = new Font("Segoe UI", 12), AutoSize = true };
            txtPeso = new TextBox { Location = new Point(50, 135), Width = 280, Font = new Font("Segoe UI", 14), BorderStyle = BorderStyle.FixedSingle };

            lblAltura = new Label { Text = "Altura (ex: 1.75):", Location = new Point(50, 185), Font = new Font("Segoe UI", 12), AutoSize = true };
            txtAltura = new TextBox { Location = new Point(50, 210), Width = 280, Font = new Font("Segoe UI", 14), BorderStyle = BorderStyle.FixedSingle };

            // Botão Estilizado
            btnCalcular = new Button {
                Text = "CALCULAR AGORA",
                Location = new Point(50, 270),
                Width = 280,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCalcular.FlatAppearance.BorderSize = 0;
            btnCalcular.Click += BtnCalcular_Click;

            // Área de Resultado
            lblResultado = new Label { 
                Text = "IMC: --", 
                Location = new Point(50, 340), 
                Height = 50,
                Width = 280, 
                TextAlign = ContentAlignment.MiddleCenter, 
                Font = new Font("Segoe UI", 20, FontStyle.Bold) 
            };
            lblStatus = new Label { 
                Text = "Status: Aguardando...", 
                Location = new Point(50, 390), 
                Width = 280, 
                TextAlign = ContentAlignment.MiddleCenter, 
                Font = new Font("Segoe UI", 12, FontStyle.Italic) 
            };

            // Adicionando ao Form
            this.Controls.AddRange(new Control[] { panelHeader, lblPeso, txtPeso, lblAltura, txtAltura, btnCalcular, lblResultado, lblStatus });
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Converte o texto para double ignorando a cultura local (aceita ponto e vírgula)
                string pesoTexto = txtPeso.Text.Replace(",", ".");
                string alturaTexto = txtAltura.Text.Replace(",", ".");

                double peso = double.Parse(pesoTexto, CultureInfo.InvariantCulture);
                double altura = double.Parse(alturaTexto, CultureInfo.InvariantCulture);

                if (altura > 0)
                {
                    // Fórmula: Peso dividido pela altura ao quadrado
                    double imc = peso / (altura * altura);
                    
                    // Atualiza o Label com 2 casas decimais
                    lblResultado.Text = $"IMC: {imc:F2}";
                    
                    // Atualiza a cor e o texto do status
                    AtualizarStatus(imc);
                }
                else
                {
                    MessageBox.Show("A altura deve ser maior que zero.", "Aviso");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, insira valores numéricos válidos (ex: 88 e 1.80).", "Erro de Formatação");
            }
        }

        private void AtualizarStatus(double imc)
        {
            if (imc < 18.5) {
                lblStatus.Text = "Status: Abaixo do Peso";
                lblStatus.ForeColor = Color.DodgerBlue;
            } else if (imc < 25) {
                lblStatus.Text = "Status: Peso Ideal";
                lblStatus.ForeColor = Color.ForestGreen;
            } else if (imc < 30) {
                lblStatus.Text = "Status: Sobrepeso";
                lblStatus.ForeColor = Color.Orange;
            } else {
                lblStatus.Text = "Status: Obesidade";
                lblStatus.ForeColor = Color.Crimson;
            }
        }
    }
}