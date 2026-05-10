using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace mediaplayer
{
    public partial class Form1 : Form
    {
        private dynamic player;
        private System.Windows.Forms.Timer stateTimer;

        public Form1()
        {
            InitializeComponent();
            InitializePlayer();
        }

        private void InitializePlayer()
        {
            // 建立 COM 物件 (Windows Media Player ActiveX)
            Type wmpType = Type.GetTypeFromProgID("WMPlayer.OCX");
            if (wmpType == null)
            {
                MessageBox.Show("Windows Media Player COM object not available on this machine.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            player = Activator.CreateInstance(wmpType);

            // 使用 Timer 定期讀取 playState 更新 UI（避免在沒有設置 COM 互操作參考時處理事件）
            stateTimer = new System.Windows.Forms.Timer();
            stateTimer.Interval = 300; // ms
            stateTimer.Tick += StateTimer_Tick;
            stateTimer.Start();
        }

        private void StateTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (player == null) return;
                // playState 屬性為整數，對應 WMPLib.WMPPlayState
                int st = (int)player.playState;
                string stateName = GetPlayStateName(st);
                this.lblState.Text = "State: " + stateName;
            }
            catch
            {
                // ignore intermittent COM errors
            }
        }

        private string GetPlayStateName(int state)
        {
            switch (state)
            {
                case 0: return "Undefined";
                case 1: return "Stopped";
                case 2: return "Paused";
                case 3: return "Playing";
                case 4: return "ScanForward";
                case 5: return "ScanReverse";
                case 6: return "Buffering";
                case 7: return "Waiting";
                case 8: return "MediaEnded";
                case 9: return "Transitioning";
                case 10: return "Ready";
                case 11: return "Reconnecting";
                case 12: return "Last";
                default: return state.ToString();
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "影片/音訊|*.mp4;*.avi;*.wmv;*.mp3;*.wav;*.mkv|所有檔案|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    player.URL = dlg.FileName; // 指定 URL 會自動載入
                    player.controls.play();
                }
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            player.controls.play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            player.controls.pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            player.controls.stop();
            // 若要釋放媒體可清空 URL
            // player.URL = string.Empty;
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "影片/音訊|*.mp4;*.avi;*.wmv;*.mp3;*.wav;*.mkv|所有檔案|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    // 與 btnOpen 相同的功能：載入並播放
                    player.URL = dlg.FileName;
                    player.controls.play();
                }
            }
        }
    }
}
