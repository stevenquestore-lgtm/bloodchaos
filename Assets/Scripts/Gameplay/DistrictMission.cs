using UnityEngine;

namespace Cheprasov.Gameplay
{
    public sealed class DistrictMission : MonoBehaviour
    {
        private Transform player;
        private int stage;
        private int cash;
        private GameObject marker;
        private GUIStyle panelStyle, titleStyle, bodyStyle, buttonStyle;
        private string notice = "Найди механика во дворе и поговори с ним.";

        private readonly Vector3[] targets =
        {
            new Vector3(12f, 0f, 12f),
            new Vector3(48f, 0f, 12f),
            new Vector3(48f, 0f, 48f)
        };

        private readonly string[] objectives =
        {
            "Найди механика во дворе.",
            "Забери посылку на старом складе.",
            "Отнеси посылку к месту встречи у моста.",
            "Задание выполнено. Район теперь твой."
        };

        private void Start()
        {
            player = transform;
            stage = Mathf.Clamp(PlayerPrefs.GetInt("cheprasov_mission_stage", 0), 0, 3);
            cash = PlayerPrefs.GetInt("cheprasov_cash", 0);
            CreateMarker();
        }

        private void Update()
        {
            if (stage >= 3 || marker == null) return;
            Vector3 destination = targets[stage];
            marker.transform.position = new Vector3(destination.x, 1.25f + Mathf.Sin(Time.time * 2f) * 0.25f, destination.z);
            if (Input.GetKeyDown(KeyCode.E)) TryInteract();
        }

        private void CreateMarker()
        {
            marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Mission objective marker";
            marker.transform.localScale = new Vector3(1.15f, 0.12f, 1.15f);
            var collider = marker.GetComponent<Collider>();
            if (collider) Destroy(collider);
            var material = new Material(Shader.Find("Standard"));
            material.color = new Color(1f, 0.62f, 0.12f);
            marker.GetComponent<Renderer>().material = material;
            marker.SetActive(stage < 3);
        }

        private void TryInteract()
        {
            if (stage >= 3) return;
            float distance = Vector3.Distance(
                new Vector3(player.position.x, 0f, player.position.z), targets[stage]);
            if (distance > 4.5f)
            {
                notice = "Подойди ближе к отмеченному месту.";
                return;
            }

            stage++;
            if (stage == 1) notice = "Механик: Забери пакет на старом складе. И без лишних вопросов.";
            else if (stage == 2) notice = "Пакет у тебя. Отнеси его к мосту.";
            else
            {
                cash += 500;
                notice = "Дело сделано. Получено: $500.";
            }

            PlayerPrefs.SetInt("cheprasov_mission_stage", stage);
            PlayerPrefs.SetInt("cheprasov_cash", cash);
            PlayerPrefs.Save();
            if (marker) marker.SetActive(stage < 3);
        }

        private void OnGUI()
        {
            if (panelStyle == null)
            {
                panelStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = Mathf.Max(15, Screen.width / 75), wordWrap = true };
                titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(18, Screen.width / 62), fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.72f, 0.28f) } };
                bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.width / 85), wordWrap = true, normal = { textColor = Color.white } };
                buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Max(16, Screen.width / 75), fontStyle = FontStyle.Bold };
            }

            float left = 18f;
            GUI.Box(new Rect(left, 18f, Mathf.Min(440f, Screen.width * 0.48f), 118f), GUIContent.none, panelStyle);
            GUI.Label(new Rect(left + 14f, 25f, 400f, 30f), "ЧЕПРАСОВ: ПОСЛЕДНИЙ РАЙОН", titleStyle);
            GUI.Label(new Rect(left + 14f, 58f, 400f, 28f), "НАЛИЧНЫЕ: $" + cash, bodyStyle);
            GUI.Label(new Rect(left + 14f, 86f, Mathf.Min(410f, Screen.width * 0.44f), 44f), objectives[stage], bodyStyle);

            if (stage < 3)
            {
                float distance = Vector3.Distance(player.position, targets[stage]);
                GUI.Label(new Rect(left, 142f, 400f, 30f), "ДО ЦЕЛИ: " + Mathf.RoundToInt(distance) + " м", bodyStyle);
                Rect action = new Rect(Screen.width - 190f, Screen.height - 118f, 168f, 88f);
                if (GUI.Button(action, "ВЗАИМОДЕЙСТВИЕ", buttonStyle)) TryInteract();
            }
            else
            {
                GUI.Label(new Rect(left, 142f, 440f, 48f), notice, bodyStyle);
            }
        }
    }
}