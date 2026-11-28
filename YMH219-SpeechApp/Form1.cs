using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechService _speechService;

        // Üst Durum Çubuğu
        private Panel topbar;
        private Label lblActiveState;

        // Sol Panel (Text-to-Speech)
        private Panel ttsPanel;
        private RichTextBox rtbTtsInput;
        private ComboBox cmbVoices;
        private TrackBar trkRate;
        private Label lblRateValue;
        private Button btnSpeak;
        private Button btnPause;
        private Button btnStopSpeak;
        private Button btnClearTts;

        // Sağ Panel (Speech-to-Text)
        private Panel sttPanel;
        private RichTextBox rtbSttOutput;
        private ListBox lstTimestamps;
        private Button btnStartListen;
        private Button btnStopListen;
        private Button btnSaveTxt;
        private Button btnClearStt;

        public Form1()
        {
            InitializeComponent();
            _speechService = new SpeechService();
            BuildInterface();
            BindEvents();
            LoadVoices();

            FormClosing += (s, e) => _speechService.Dispose();
        }

        private void BuildInterface()
        {
            Text = "NEXUS SPEECH STUDIO (TTS & STT)";
            Size = new Size(1150, 720);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            // Üst Bar
            topbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label title = new Label
            {
                Text = "🎙️  NEXUS SPEECH STUDIO",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 18),
                AutoSize = true
            };

            lblActiveState = new Label
            {
                Text = "● DURUM: Hazır (Beklemede)",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Dock = DockStyle.Right,
                Width = 480,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 25, 0)
            };

            topbar.Controls.Add(title);
            topbar.Controls.Add(lblActiveState);

            // Ana İki Sütunlu Yerleşim
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(15)
            };
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // --- SOL PANEL: TEXT-TO-SPEECH ---
            ttsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(8),
                Padding = new Padding(18)
            };

            Label lblTtsTitle = new Label
            {
                Text = "🔊  TEXT-TO-SPEECH (Metni Seslendir)",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(129, 140, 248),
                Location = new Point(18, 15),
                AutoSize = true
            };

            rtbTtsInput = new RichTextBox
            {
                Location = new Point(18, 52),
                Size = new Size(490, 280),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "Hello! Welcome to the Object-Oriented Programming Speech Studio application.",
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblVoice = new Label
            {
                Text = "Ses Seçimi:",
                Location = new Point(18, 350),
                AutoSize = true,
                ForeColor = Color.LightGray
            };

            cmbVoices = new ComboBox
            {
                Location = new Point(120, 347),
                Size = new Size(388, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblRate = new Label
            {
                Text = "Okuma Hızı:",
                Location = new Point(18, 395),
                AutoSize = true,
                ForeColor = Color.LightGray
            };

            trkRate = new TrackBar
            {
                Location = new Point(115, 390),
                Size = new Size(320, 45),
                Minimum = -10,
                Maximum = 10,
                Value = 0,
                TickFrequency = 2,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblRateValue = new Label
            {
                Text = "0",
                Location = new Point(450, 395),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnSpeak = CreateButton("▶ Başlat", new Point(18, 455), new Size(115, 42), Color.FromArgb(16, 185, 129));
            btnPause = CreateButton("⏸ Duraklat", new Point(143, 455), new Size(115, 42), Color.FromArgb(245, 158, 11));
            btnStopSpeak = CreateButton("■ Durdur", new Point(268, 455), new Size(115, 42), Color.FromArgb(239, 68, 68));
            btnClearTts = CreateButton("🗑 Temizle", new Point(393, 455), new Size(115, 42), Color.FromArgb(71, 85, 105));

            ttsPanel.Controls.AddRange(new Control[]
            {
                lblTtsTitle, rtbTtsInput, lblVoice, cmbVoices,
                lblRate, trkRate, lblRateValue,
                btnSpeak, btnPause, btnStopSpeak, btnClearTts
            });

            // --- SAĞ PANEL: SPEECH-TO-TEXT ---
            sttPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(8),
                Padding = new Padding(18)
            };

            Label lblSttTitle = new Label
            {
                Text = "🎤  SPEECH-TO-TEXT (Konuşmayı Metne Çevir)",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                Location = new Point(18, 15),
                AutoSize = true
            };

            rtbSttOutput = new RichTextBox
            {
                Location = new Point(18, 52),
                Size = new Size(490, 200),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblHistory = new Label
            {
                Text = "Zaman Damgalı Tanıma Geçmişi:",
                Location = new Point(18, 265),
                AutoSize = true,
                ForeColor = Color.LightGray
            };

            lstTimestamps = new ListBox
            {
                Location = new Point(18, 290),
                Size = new Size(490, 145),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(148, 163, 184),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            btnStartListen = CreateButton("🎙 Dinlemeyi Başlat", new Point(18, 455), new Size(155, 42), Color.FromArgb(99, 102, 241));
            btnStopListen = CreateButton("⏹ Durdur", new Point(183, 455), new Size(105, 42), Color.FromArgb(239, 68, 68));
            btnStopListen.Enabled = false;
            btnSaveTxt = CreateButton("💾 .TXT Kaydet", new Point(298, 455), new Size(115, 42), Color.FromArgb(14, 165, 233));
            btnClearStt = CreateButton("🗑 Temizle", new Point(423, 455), new Size(90, 42), Color.FromArgb(71, 85, 105));

            sttPanel.Controls.AddRange(new Control[]
            {
                lblSttTitle, rtbSttOutput, lblHistory, lstTimestamps,
                btnStartListen, btnStopListen, btnSaveTxt, btnClearStt
            });

            mainGrid.Controls.Add(ttsPanel, 0, 0);
            mainGrid.Controls.Add(sttPanel, 1, 0);

            Controls.Add(mainGrid);
            Controls.Add(topbar);
        }

        private Button CreateButton(string text, Point location, Size size, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadVoices()
        {
            var voices = _speechService.GetInstalledVoices();
            cmbVoices.Items.Clear();
            foreach (var v in voices)
            {
                cmbVoices.Items.Add(v);
            }
            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
        }

        private void BindEvents()
        {
            _speechService.OnStatusChanged += status =>
            {
                if (InvokeRequired) { Invoke(new Action(() => lblActiveState.Text = $"● DURUM: {status}")); return; }
                lblActiveState.Text = $"● DURUM: {status}";
            };

            _speechService.OnSpeechRecognized += text =>
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => AppendRecognizedText(text)));
                    return;
                }
                AppendRecognizedText(text);
            };

            _speechService.OnError += err =>
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        btnStartListen.Enabled = true;
                        btnStopListen.Enabled = false;
                        MessageBox.Show(err, "Uyarı / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }));
                    return;
                }
                btnStartListen.Enabled = true;
                btnStopListen.Enabled = false;
                MessageBox.Show(err, "Uyarı / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            cmbVoices.SelectedIndexChanged += (s, e) =>
            {
                if (cmbVoices.SelectedItem != null)
                {
                    _speechService.SetVoice(cmbVoices.SelectedItem.ToString());
                }
            };

            trkRate.Scroll += (s, e) =>
            {
                lblRateValue.Text = trkRate.Value.ToString();
                _speechService.SetRate(trkRate.Value);
            };

            btnSpeak.Click += (s, e) => _speechService.SpeakAsync(rtbTtsInput.Text);
            btnPause.Click += (s, e) => _speechService.PauseOrResume();
            btnStopSpeak.Click += (s, e) => _speechService.StopSpeaking();
            btnClearTts.Click += (s, e) =>
            {
                _speechService.StopSpeaking();
                rtbTtsInput.Clear();
            };

            btnStartListen.Click += (s, e) =>
            {
                _speechService.StartListening();
                if (_speechService.IsListening)
                {
                    btnStartListen.Enabled = false;
                    btnStopListen.Enabled = true;
                }
            };

            btnStopListen.Click += (s, e) =>
            {
                _speechService.StopListening();
                btnStartListen.Enabled = true;
                btnStopListen.Enabled = false;
            };

            btnClearStt.Click += (s, e) =>
            {
                rtbSttOutput.Clear();
                lstTimestamps.Items.Clear();
            };

            btnSaveTxt.Click += (s, e) => SaveRecognizedText();
        }

        private void AppendRecognizedText(string text)
        {
            rtbSttOutput.AppendText(text + " ");
            lstTimestamps.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
            lstTimestamps.TopIndex = lstTimestamps.Items.Count - 1;
        }

        private void SaveRecognizedText()
        {
            if (string.IsNullOrWhiteSpace(rtbSttOutput.Text))
            {
                MessageBox.Show("Kaydedilecek dönüştürülmüş metin bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"SpeechToText_{DateTime.Now:yyyyMMdd_HHmm}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, rtbSttOutput.Text);
                    MessageBox.Show("Metin dosyası başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}