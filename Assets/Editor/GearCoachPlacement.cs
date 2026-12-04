using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class GearCoachPlacement
{
    const string Menu = "Tools/GearCoach/";
    const string Action = "Place GearCoach objects";

    static Transform Child(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child != null) return child;
        child = new GameObject(name).transform;
        Undo.RegisterCreatedObjectUndo(child.gameObject, Action);
        Undo.SetTransformParent(child, parent, Action);
        return child;
    }

    static void Place(Transform t, Vector3 point, Quaternion orientation)
    {
        Undo.RecordObject(t, Action);
        t.SetPositionAndRotation(point, orientation);
        t.localScale = Vector3.one;
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }

    static Renderer Mesh(Transform model, string name)
    {
        var mesh = model.GetComponentsInChildren<MeshRenderer>(true)
            .FirstOrDefault(r => string.Equals(r.name, name, StringComparison.OrdinalIgnoreCase));
        if (!mesh) throw new InvalidOperationException("Missing Safari mesh: " + name);
        return mesh;
    }

    [MenuItem(Menu + "1. Align Safari and place markers")]
    static void AlignSafari()
    {
        var cockpit = GameObject.Find("CarCockpit");
        if (!cockpit || !cockpit.transform.Find("safari"))
            throw new InvalidOperationException("Open the driving scene with CarCockpit/safari.");
        Transform root = cockpit.transform, model = root.Find("safari");
        var wheels = new[] {"wheel_fl","wheel_fr","wheel_rl","wheel_rr"}
            .Select(n => Mesh(model, n)).ToArray();
        var steering = Mesh(model, "steeringwheel");
        Vector3 Front() => (wheels[0].bounds.center + wheels[1].bounds.center) / 2f;
        Vector3 Rear() => (wheels[2].bounds.center + wheels[3].bounds.center) / 2f;
        Vector3 forward = Front() - Rear();
        Vector3 right = wheels[1].bounds.center - wheels[0].bounds.center;
        Vector3 up = Vector3.Cross(forward, right);
        if (forward.magnitude < 0.0001f || up.sqrMagnitude < 1e-12f)
            throw new InvalidOperationException("Wheel geometry has invalid bounds.");
        Undo.RecordObject(model, Action);
        model.rotation = Quaternion.Inverse(Quaternion.LookRotation(forward, up)) * model.rotation;
        model.localScale *= 3.1088f / Vector3.Distance(Front(), Rear());
        Vector3 center = (Front() + Rear()) / 2f;
        model.position -= new Vector3(center.x, wheels.Min(w => w.bounds.min.y), center.z);
        PrefabUtility.RecordPrefabInstancePropertyModifications(model);

        Vector3 hub = steering.bounds.center;
        var seat = root.Find("DriverSeatEyeTarget");
        if (!seat) seat = model.Find("DriverSeatEyeTarget");
        if (seat && seat.parent != root) Undo.SetTransformParent(seat, root, Action);
        if (!seat) seat = Child(root, "DriverSeatEyeTarget");
        Place(seat, hub + new Vector3(0,.32f,-.52f), Quaternion.identity);
        Place(Child(root,"WheelMount"), hub, Quaternion.Euler(23f,0,0));
        Place(Child(root,"LeverMount"), hub + new Vector3(-.34f,-.48f,-.22f), Quaternion.identity);
        Place(Child(root,"ClutchMount"), hub + new Vector3(-.34f,.02f,-.08f), Quaternion.identity);
        Place(Child(root,"HUDMount"), seat.position + new Vector3(0,-.10f,.85f), Quaternion.identity);
        Debug.Log("Safari aligned. Wheel center " + hub.ToString("F4") + ", eye target " + seat.position.ToString("F4"));
        Selection.activeGameObject = seat.gameObject;
    }

    [MenuItem(Menu + "3. Copy Safari wheel onto interactive wheel")]
    static void CopyWheel()
    {
        var root = GameObject.Find("CarCockpit");
        if (!root) throw new InvalidOperationException("Open the driving scene.");
        var mount = root.transform.Find("WheelMount/InteractiveSteeringWheel");
        var model = root.transform.Find("safari");
        if (!mount || !model) throw new InvalidOperationException("Place InteractiveSteeringWheel under WheelMount first.");
        var source = Mesh(model,"steeringwheel");
        if (mount.Find("SafariWheelVisual")) throw new InvalidOperationException("Wheel visual already exists.");
        var copy = UnityEngine.Object.Instantiate(source.gameObject,source.transform.parent);
        copy.name = "SafariWheelVisual";
        Undo.RegisterCreatedObjectUndo(copy, Action);
        Undo.SetTransformParent(copy.transform, mount, Action);
        Undo.RecordObject(source, Action);
        source.enabled = false;
        PrefabUtility.RecordPrefabInstancePropertyModifications(source);
    }
    [MenuItem(Menu + "2. Fit selected road art to 20 metres")]
    static void FitRoad()
    {
        Transform art = Selection.activeTransform;
        if (!art || !art.gameObject.scene.IsValid() || !art.parent || art.parent.name != "RoadFit")
            throw new InvalidOperationException("Select the road model directly under RoadTile_0/RoadFit.");
        Transform fit = art.parent;
        Renderer[] meshes = art.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).ToArray();
        if (meshes.Length == 0) throw new InvalidOperationException("Road model needs visible meshes.");
        Bounds BoundsOfArt()
        {
            Bounds b = meshes[0].bounds;
            foreach (var mesh in meshes) b.Encapsulate(mesh.bounds);
            return b;
        }
        Bounds bounds = BoundsOfArt();
        if (Mathf.Min(bounds.size.x, bounds.size.z) < 0.0001f)
            throw new InvalidOperationException("Place road flat, long direction along Z.");
        Undo.RecordObject(fit, Action);
        fit.localScale = Vector3.Scale(fit.localScale, new Vector3(7f/bounds.size.x,1,20f/bounds.size.z));
        bounds = BoundsOfArt();
        Vector3 topCenter = new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        fit.position += fit.parent.position - topCenter;
        Debug.Log("Road fitted. Check both seams and the road surface before duplicating.");
    }
}

