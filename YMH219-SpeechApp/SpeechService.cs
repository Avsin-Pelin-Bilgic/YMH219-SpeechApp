using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public class SpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private SpeechRecognitionEngine _recognizer;

        public event Action<string> OnStatusChanged;
        public event Action<string> OnSpeechRecognized;
        public event Action<string> OnError;
        public event Action OnSpeakCompleted;

        public bool IsListening { get; private set; }

        public SpeechService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            _synthesizer.SpeakCompleted += (s, e) =>
            {
                OnStatusChanged?.Invoke("Hazır (Beklemede)");
                OnSpeakCompleted?.Invoke();
            };
        }

        public List<string> GetInstalledVoices()
        {
            return _synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public void SetVoice(string voiceName)
        {
            if (!string.IsNullOrWhiteSpace(voiceName))
            {
                _synthesizer.SelectVoice(voiceName);
            }
        }

        public void SetRate(int rate)
        {
            // -10 ile +10 arası hız ayarı
            _synthesizer.Rate = Math.Max(-10, Math.Min(10, rate));
        }

        public void SpeakAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                OnError?.Invoke("Seslendirilecek metin alanı boş bırakılamaz.");
                return;
            }

            try
            {
                if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                    OnStatusChanged?.Invoke("Text-to-Speech: Okuma devam ediyor...");
                    return;
                }

                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.SpeakAsync(text);
                OnStatusChanged?.Invoke("Text-to-Speech: Metin sesli okunuyor...");
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Seslendirme hatası: {ex.Message}");
            }
        }

        public void PauseOrResume()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Speaking)
                {
                    _synthesizer.Pause();
                    OnStatusChanged?.Invoke("Text-to-Speech: Duraklatıldı");
                }
                else if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                    OnStatusChanged?.Invoke("Text-to-Speech: Okuma devam ediyor...");
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Duraklatma hatası: {ex.Message}");
            }
        }

        public void StopSpeaking()
        {
            try
            {
                _synthesizer.SpeakAsyncCancelAll();
                OnStatusChanged?.Invoke("Hazır (Beklemede)");
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Durdurma hatası: {ex.Message}");
            }
        }

        public void StartListening()
        {
            if (IsListening) return;

            try
            {
                var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
                if (recognizers.Count == 0)
                {
                    OnError?.Invoke("Sistemde yüklü bir konuşma tanıma (Speech Recognition) paketi bulunamadı. Windows Dil ayarlarından İngilizce (en-US) konuşma paketini etkinleştirin.");
                    return;
                }

                _recognizer = new SpeechRecognitionEngine(recognizers[0]);
                _recognizer.LoadGrammar(new DictationGrammar());
                _recognizer.SetInputToDefaultAudioDevice();

                _recognizer.SpeechRecognized += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Result?.Text))
                    {
                        OnSpeechRecognized?.Invoke(e.Result.Text);
                    }
                };

                _recognizer.RecognizeCompleted += (s, e) =>
                {
                    IsListening = false;
                    if (e.Error != null)
                    {
                        OnError?.Invoke($"Mikrofon/Tanıma hatası: {e.Error.Message}");
                    }
                    OnStatusChanged?.Invoke("Hazır (Beklemede)");
                };

                _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                IsListening = true;
                OnStatusChanged?.Invoke("Speech-to-Text: Mikrofon dinleniyor, konuşabilirsiniz...");
            }
            catch (InvalidOperationException)
            {
                IsListening = false;
                OnError?.Invoke("Mikrofon bulunamadı veya başka bir uygulama tarafından kullanılıyor.");
            }
            catch (Exception ex)
            {
                IsListening = false;
                OnError?.Invoke($"Konuşma tanıma başlatılamadı: {ex.Message}");
            }
        }

        public void StopListening()
        {
            if (!IsListening || _recognizer == null) return;

            try
            {
                _recognizer.RecognizeAsyncStop();
                IsListening = false;
                OnStatusChanged?.Invoke("Hazır (Beklemede)");
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Dinleme durdurulurken hata oluştu: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _synthesizer?.Dispose();
            _recognizer?.Dispose();
        }
    }
}