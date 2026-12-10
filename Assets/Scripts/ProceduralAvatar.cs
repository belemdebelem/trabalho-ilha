using UnityEngine;

/// <summary>A small generated humanoid with simple locomotion animation for the asset-free prototype.</summary>
[RequireComponent(typeof(CharacterController))]
public sealed class ProceduralAvatar : MonoBehaviour
{
    Transform leftArm;
    Transform rightArm;
    Transform leftLeg;
    Transform rightLeg;
    CharacterController character;
    float phase;

    void Awake()
    {
        character = GetComponent<CharacterController>();
        var baseRenderer = GetComponent<Renderer>();
        if (baseRenderer) baseRenderer.enabled = false;

        var body = Part("Corpo", PrimitiveType.Capsule, transform, new Vector3(0, .22f, 0), new Vector3(.52f, .43f, .34f), new Color(.12f, .30f, .48f));
        body.transform.localRotation = Quaternion.Euler(0, 0, 90);
        Part("Peitoral", PrimitiveType.Sphere, transform, new Vector3(0, .25f, .08f), new Vector3(.46f, .52f, .35f), new Color(.12f, .36f, .56f));
        Part("Cabeca", PrimitiveType.Sphere, transform, new Vector3(0, .88f, .02f), new Vector3(.30f, .34f, .30f), new Color(.73f, .48f, .31f));
        Part("Cabelo", PrimitiveType.Sphere, transform, new Vector3(0, 1.00f, -.005f), new Vector3(.31f, .20f, .31f), new Color(.16f, .10f, .07f));
        Part("Mochila", PrimitiveType.Cube, transform, new Vector3(0, .28f, -.22f), new Vector3(.34f, .42f, .18f), new Color(.48f, .22f, .11f));
        Part("Cinto", PrimitiveType.Cube, transform, new Vector3(0, -.12f, 0), new Vector3(.42f, .12f, .32f), new Color(.82f, .57f, .18f));

        leftArm = Limb("Braco_Esquerdo", new Vector3(-.29f, .43f, 0), new Color(.12f, .30f, .48f), .27f, .17f);
        rightArm = Limb("Braco_Direito", new Vector3(.29f, .43f, 0), new Color(.12f, .30f, .48f), .27f, .17f);
        leftLeg = Limb("Perna_Esquerda", new Vector3(-.12f, -.14f, 0), new Color(.18f, .20f, .25f), .34f, .19f);
        rightLeg = Limb("Perna_Direita", new Vector3(.12f, -.14f, 0), new Color(.18f, .20f, .25f), .34f, .19f);
        Part("Bota_Esquerda", PrimitiveType.Cube, leftLeg, new Vector3(0, -.38f, .055f), new Vector3(.22f, .13f, .34f), new Color(.12f, .10f, .08f));
        Part("Bota_Direita", PrimitiveType.Cube, rightLeg, new Vector3(0, -.38f, .055f), new Vector3(.22f, .13f, .34f), new Color(.12f, .10f, .08f));
    }

    void Update()
    {
        float speed = new Vector3(character.velocity.x, 0, character.velocity.z).magnitude;
        float amount = Mathf.Clamp01(speed / 5.3f);
        phase += Time.deltaTime * Mathf.Lerp(2f, 11f, amount);
        float swing = Mathf.Sin(phase) * amount;
        float legAngle = swing * 34f;
        leftLeg.localRotation = Quaternion.Euler(legAngle, 0, 0);
        rightLeg.localRotation = Quaternion.Euler(-legAngle, 0, 0);
        leftArm.localRotation = Quaternion.Euler(-legAngle * .75f, 0, -5f);
        rightArm.localRotation = Quaternion.Euler(legAngle * .75f, 0, 5f);

        if (!character.isGrounded)
        {
            leftLeg.localRotation = Quaternion.Euler(-24f, 0, 0);
            rightLeg.localRotation = Quaternion.Euler(24f, 0, 0);
            leftArm.localRotation = Quaternion.Euler(-28f, 0, -12f);
            rightArm.localRotation = Quaternion.Euler(-28f, 0, 12f);
        }
    }

    Transform Limb(string name, Vector3 pivot, Color color, float length, float width)
    {
        var joint = new GameObject(name).transform;
        joint.SetParent(transform, false);
        joint.localPosition = pivot;
        Part("Malha", PrimitiveType.Capsule, joint, new Vector3(0, -length * .5f, 0), new Vector3(width, length * .5f, width), color);
        return joint;
    }

    static GameObject Part(string name, PrimitiveType shape, Transform parent, Vector3 localPosition, Vector3 localScale, Color color)
    {
        var part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        var collider = part.GetComponent<Collider>();
        if (collider) Object.Destroy(collider);
        var renderer = part.GetComponent<Renderer>();
        renderer.material.color = color;
        return part;
    }
}
