using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RGR
{
    public sealed class PrototypePanel : MonoBehaviour
    {
        public TargetGame game;
        public Text state, shots, hits, result;
        public Button restore, restart;
        public Toggle hints;
        public Slider volume;
        public GameObject instructions;
        int lastShots=-1, lastHits=-1, lastState=-1, lastTarget=-1;
        string lastMessage;
        bool restarting;
        float fullShotVolume;

        void Awake()
        {
            if (game.courtyardEffects)
                fullShotVolume = game.courtyardEffects.shotSpeaker.volume;
        }

        void OnEnable()
        {
            restore.onClick.AddListener(game.RestoreTargets);
            restart.onClick.AddListener(Restart);
            hints.onValueChanged.AddListener(SetHints);
            volume.onValueChanged.AddListener(SetVolume);
            SetHints(hints.isOn);
            SetVolume(volume.value);
        }
        void OnDisable()
        {
            restore.onClick.RemoveListener(game.RestoreTargets);
            restart.onClick.RemoveListener(Restart);
            hints.onValueChanged.RemoveListener(SetHints);
            volume.onValueChanged.RemoveListener(SetVolume);
        }
        void LateUpdate()
        {
            int current = game.InFlight ? 2 : game.socket.Ready ? 1 : game.socket.LoadedBall ? 3 : game.socket.InReach ? 4 : 0;
            if (game.chest && !game.chest.IsOpen) current = 5;
            if (game.chest && !game.InFlight && game.Shots >= game.chest.rounds.Length) current = 6;
            int target = game.selector.Index;
            if (lastState!=current || lastTarget!=target)
            {
                string status = current==4 ? "Куля біля отвору" : current==3 ? "Куля входить у ствол" : current==2 ? "Куля в польоті" : current==1 ? "Гармату заряджено" : "Гармата порожня";
                if (current==5) status="Скриня замкнена";
                if (current==6) status="Ядра закінчилися";
                state.text = target < 0 ? status : status + "   ·   Позначка " + (target+1);
                lastState=current; lastTarget=target;
            }
            if(lastShots!=game.Shots){lastShots=game.Shots; shots.text="Постріли   "+lastShots;}
            if(lastHits!=game.Hits){lastHits=game.Hits; hits.text="Влучання   "+lastHits;}
            string message=current==4 ? "Відпустіть кулю." : current==1 ? "Потягніть червоний важіль до себе." : current==3 ? "Зачекайте, доки зміниться колір обідка." : game.Message;
            if (current==5) message=game.chest.keySocket.ReadyToRelease
                ? "Відпустіть ключ, щоб вставити його в замок."
                : "Піднесіть кінчик ключа до замкової щілини.";
            if (current==6) message="Перезапустіть сцену для нового запасу ядер.";
            if(lastMessage!=message){lastMessage=message; result.text=message;}
        }
        void SetHints(bool value) => instructions.SetActive(value);
        void SetVolume(float value)
        {
            game.effects.volume = value;
            if (game.courtyardEffects)
                game.courtyardEffects.shotSpeaker.volume = fullShotVolume * value;
        }
        void Restart()
        {
            if(restarting) return;
            restarting=true;
            SceneManager.LoadSceneAsync(gameObject.scene.name);
        }
    }
}
