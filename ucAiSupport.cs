using System.Text;
using SafeA.Services;

namespace SafeA
{
    public partial class ucAiSupport : UserControl
    {
        private const string SystemPrompt =
            "Sen SAFE-A diş hekimliği klinik asistanısın. Sadece doğal, hatasız ve tıbbi açıdan doğru Türkçe kullan. " +
            "Kesinlikle yıldız (**), kare (##) veya Markdown işareti kullanma; düz metin yaz. " +
            "Soruları kısa, öz ve maddeler halinde şu 3 başlıkla yanıtla:\n" +
            "1. Olası Nedenler\n" +
            "2. Ne Yapılmalı?\n" +
            "3. Ne Zaman Hekime Başvurulmalı?\n" +
            "Son cümlede kesin tanı ve tedavinin diş hekimine ait olduğunu belirt.";

        private readonly List<ChatMessage> history = new List<ChatMessage>();
        private readonly OllamaClient ollama = new OllamaClient();
        private CancellationTokenSource cts;

        public ucAiSupport()
        {
            InitializeComponent();
            ApplyTheme();
            StartNewChat();
        }

        private void ApplyTheme()
        {
            BackColor = UiHelper.Background;
            pnlHeader.BackColor = UiHelper.Background;
            pnlInput.BackColor = UiHelper.Background;
            flpMessages.BackColor = UiHelper.Card;

            lblTitle.ForeColor = UiHelper.Primary;
            lblDisclaimer.ForeColor = UiHelper.TextMuted;
            lblStatus.ForeColor = UiHelper.TextMuted;

            UiHelper.StyleButton(btnSend, UiHelper.Primary, UiHelper.PrimaryHover, Color.White);
            UiHelper.StyleButton(btnClearChat, UiHelper.Border, ColorTranslator.FromHtml("#CBD5E1"), UiHelper.TextDark);
        }

        private void StartNewChat()
        {
            history.Clear();
            history.Add(new ChatMessage { Role = "system", Content = SystemPrompt });

            flpMessages.Controls.Clear();
            AddBubble("Merhaba! Ben SAFE-A klinik asistanıyım. Protez tedavileri, materyal seçimi, tedavi sonrası şikayetler veya " +
                      "hasta değerlendirmesi hakkında detaylı sorularınızı yanıtlayabilirim.", false);
        }

        private async Task SendMessageAsync()
        {
            string text = txtMessage.Text.Trim();
            if (text == "" || cts != null) return;

            txtMessage.Clear();
            AddBubble(text, true);
            history.Add(new ChatMessage { Role = "user", Content = text });

            SetBusy(true);
            cts = new CancellationTokenSource();

            Panel botRow = null;
            Label botLabel = null;
            var fullText = new StringBuilder();
            int chunkCount = 0;

            try
            {
                await foreach (string piece in ollama.StreamAsync(history, cts.Token))
                {
                    if (botRow == null)
                    {
                        botRow = AddBubble("", false);
                        botLabel = (Label)botRow.Controls[0];
                    }

                    fullText.Append(piece.Replace("**", "").Replace("##", ""));
                    chunkCount++;

                    if (chunkCount % 3 == 0)
                    {
                        botLabel.Text = fullText.ToString();
                        LayoutRow(botRow);
                        botLabel.Update();
                        flpMessages.ScrollControlIntoView(botRow);
                    }
                }

                string finalAnswer = fullText.ToString().Trim();
                if (finalAnswer == "")
                {
                    if (botLabel != null) botLabel.Text = "Yanıt alınamadı, lütfen tekrar deneyin.";
                    else AddBubble("Yanıt alınamadı, lütfen tekrar deneyin.", false);
                }
                else
                {
                    if (botLabel != null)
                    {
                        botLabel.Text = finalAnswer;
                        LayoutRow(botRow);
                        flpMessages.ScrollControlIntoView(botRow);
                    }
                    history.Add(new ChatMessage { Role = "assistant", Content = finalAnswer });
                }
            }
            catch (HttpRequestException)
            {
                RemoveLastUserMessage();
                AddBubble("Yerel AI servisine bağlanılamadı. Lütfen Ollama'nın çalıştığından emin olun " +
                          "(komut satırında: ollama serve) ve tekrar deneyin.", false, true);
            }
            catch (TaskCanceledException)
            {
                RemoveLastUserMessage();
                if (!IsDisposed)
                    AddBubble("İstek zaman aşımına uğradı veya iptal edildi.", false, true);
            }
            catch (Exception ex)
            {
                RemoveLastUserMessage();
                AddBubble("Bir hata oluştu: " + ex.Message, false, true);
            }
            finally
            {
                cts?.Dispose();
                cts = null;
                if (!IsDisposed) SetBusy(false);
            }
        }

        private void RemoveLastUserMessage()
        {
            if (history.Count > 0 && history[history.Count - 1].Role == "user")
                history.RemoveAt(history.Count - 1);
        }

        private void SetBusy(bool busy)
        {
            btnSend.Enabled = !busy;
            btnSend.Text = busy ? "..." : "Gönder";
            lblStatus.Text = busy ? "Asistan yanıtlıyor..." : "";
        }

        private Panel AddBubble(string text, bool isUser, bool isError = false)
        {
            if (IsDisposed) return null;

            var row = new Panel { Margin = new Padding(0, 4, 0, 4), BackColor = flpMessages.BackColor, Tag = isUser };
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F),
                Padding = new Padding(12, 8, 12, 8),
                BackColor = isError ? ColorTranslator.FromHtml("#FEE2E2")
                          : isUser ? UiHelper.Primary
                          : UiHelper.Background,
                ForeColor = isError ? ColorTranslator.FromHtml("#B91C1C")
                          : isUser ? Color.White
                          : UiHelper.TextDark
            };
            row.Controls.Add(lbl);
            flpMessages.Controls.Add(row);

            LayoutRow(row);
            flpMessages.ScrollControlIntoView(row);
            return row;
        }

        private void LayoutRow(Panel row)
        {
            Label lbl = (Label)row.Controls[0];
            int width = Math.Max(200, flpMessages.ClientSize.Width - flpMessages.Padding.Horizontal - 20);

            row.Width = width;
            lbl.MaximumSize = new Size((int)(width * 0.85), 0);
            row.Height = lbl.PreferredHeight;
            lbl.Left = (bool)row.Tag ? width - lbl.Width : 0;
        }

        private void flpMessages_Resize(object sender, EventArgs e)
        {
            foreach (Control c in flpMessages.Controls)
                if (c is Panel row) LayoutRow(row);
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private void btnClearChat_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            StartNewChat();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            cts?.Cancel();
            base.OnHandleDestroyed(e);
        }
    }
}