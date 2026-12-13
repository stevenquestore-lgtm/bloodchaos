using UnityEngine;

namespace Cheprasov.World
{
    public sealed class CityWorld : MonoBehaviour
    {
        [SerializeField] private int blocks = 7;
        [SerializeField] private float blockSpacing = 24f;

        private void Start()
        {
            if (transform.childCount > 0) return;
            BuildGround();
            BuildRoads();
            BuildBuildings();
            BuildStreetLights();
        }

        private void BuildGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Asphalt district";
            ground.transform.SetParent(transform);
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.13f, 0.14f));
        }

        private void BuildRoads()
        {
            for (int i = -blocks / 2; i <= blocks / 2; i++)
            {
                MakeCube("Road X " + i, new Vector3(i * blockSpacing, 0.025f, 0), new Vector3(7f, 0.05f, 180f), new Color(0.075f, 0.08f, 0.085f));
                MakeCube("Road Z " + i, new Vector3(0, 0.03f, i * blockSpacing), new Vector3(180f, 0.05f, 7f), new Color(0.075f, 0.08f, 0.085f));
            }
        }

        private void BuildBuildings()
        {
            Random.InitState(2027);
            for (int x = -blocks / 2; x <= blocks / 2; x++)
            for (int z = -blocks / 2; z <= blocks / 2; z++)
            {
                if (Mathf.Abs(x) + Mathf.Abs(z) < 2) continue;
                float h = Random.Range(8f, 30f);
                Vector3 p = new Vector3(x * blockSpacing + 11f, h / 2f, z * blockSpacing + 11f);
                MakeCube("Building " + x + "_" + z, p, new Vector3(Random.Range(10f, 15f), h, Random.Range(10f, 15f)),
                    Color.Lerp(new Color(0.18f, 0.19f, 0.2f), new Color(0.38f, 0.34f, 0.3f), Random.value));
            }
        }

        private void BuildStreetLights()
        {
            for (int i = -blocks / 2; i <= blocks / 2; i++)
            {
                Vector3 p = new Vector3(i * blockSpacing + 5f, 2.2f, -5f);
                MakeCube("Street light pole", p, new Vector3(0.12f, 4.4f, 0.12f), new Color(0.22f, 0.22f, 0.23f));
                MakeCube("Street light", p + Vector3.up * 2.2f + Vector3.right * 0.45f, new Vector3(1f, 0.12f, 0.25f), new Color(1f, 0.72f, 0.36f));
            }
        }

        private void MakeCube(string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = objectName;
            obj.transform.SetParent(transform);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().material = MakeMaterial(color);
        }

        private static Material MakeMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            return material;
        }
    }
}
