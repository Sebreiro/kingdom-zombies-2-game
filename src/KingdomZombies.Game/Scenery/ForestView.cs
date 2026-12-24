using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Forest;

namespace KingdomZombies.Game.Scenery;

/// <summary>
/// Draws the trees. Standing trees of one kind are drawn together in one batch; a tree gets nodes of its own for
/// its collider, the marks an axe left, its fall and its stump.
/// </summary>
public sealed partial class ForestView : Node3D
{
    private const float TrunkRadius = 0.25f;
    private static readonly string[] _kinds = ["nature/pine_a", "nature/pine_b", "nature/birch_a"];
    private static readonly Transform3D _hidden = new(Basis.FromScale(Vector3.Zero), Vector3.Zero);

    private readonly Dictionary<int, TreeNodes> _trees = [];
    private readonly List<MultiMesh[]> _batches = [];
    private readonly CylinderShape3D _trunkShape = new() { Radius = 0.34f, Height = 5f };

    /// <summary>Builds the batches for the trees the player was sent. Trees do not appear later, they only change.</summary>
    public void Setup(IReadOnlyCollection<TreeData> trees)
    {
        int[] counts = new int[_kinds.Length];
        foreach (TreeData tree in trees)
        {
            counts[tree.Variant % _kinds.Length]++;
        }

        for (int kind = 0; kind < _kinds.Length; kind++)
        {
            MultiMesh[] parts = [Batch(_kinds[kind], "trunk", counts[kind]), Batch(_kinds[kind], "crown", counts[kind])];
            _batches.Add(parts);
            counts[kind] = 0;
        }

        foreach (TreeData tree in trees)
        {
            int kind = tree.Variant % _kinds.Length;
            Node3D holder = new() { Position = MapSpace.ToScene(tree.X, tree.Z), Rotation = new Vector3(0f, tree.Id * 2.4f, 0f), Scale = Vector3.One * tree.Scale };
            AddChild(holder);
            _trees[tree.Id] = new TreeNodes(holder, kind, counts[kind]++);
            Show(tree);
        }
    }

    /// <summary>Shows a tree as the host now reports it.</summary>
    public void Show(TreeData tree)
    {
        if (!_trees.TryGetValue(tree.Id, out TreeNodes? nodes))
        {
            return;
        }

        bool isStanding = tree.Stage == TreeStage.Standing;
        Transform3D shown = isStanding ? nodes.Holder.Transform : _hidden;
        foreach (MultiMesh batch in _batches[nodes.Kind])
        {
            batch.SetInstanceTransform(nodes.Index, shown);
        }

        nodes.Clear();
        switch (tree.Stage)
        {
            case TreeStage.Standing:
                AddTrunk(nodes, tree);
                break;
            case TreeStage.Falling:
                AddFall(nodes, tree);
                break;
            default:
                nodes.Add(ModelLibrary.Create("nature/stump"));
                break;
        }
    }

    private MultiMesh Batch(string model, string part, int count)
    {
        MultiMesh batch = new() { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = ModelLibrary.MeshOf(model, part), InstanceCount = count };
        AddChild(new MultiMeshInstance3D { Multimesh = batch });
        return batch;
    }

    private void AddTrunk(TreeNodes nodes, TreeData tree)
    {
        TargetBody body = new() { Kind = TargetKind.Tree, Id = tree.Id, CollisionLayer = Layers.Solid, CollisionMask = 0 };
        body.AddChild(new CollisionShape3D { Shape = _trunkShape, Position = new Vector3(0f, 2.5f, 0f) });
        nodes.Add(body);
        foreach (CutData cut in tree.Cuts)
        {
            // The holder is turned and scaled, so the mark is placed in the scene and not in the holder.
            Node3D mark = ModelLibrary.Create("nature/chop_mark");
            nodes.Add(mark);
            Vector3 outward = new(Mathf.Sin(cut.Angle), 0f, Mathf.Cos(cut.Angle));
            mark.GlobalTransform = new Transform3D(
                Basis.FromEuler(new Vector3(0f, cut.Angle, 0f)),
                nodes.Holder.GlobalPosition + (outward * TrunkRadius * tree.Scale) + new Vector3(0f, cut.Height, 0f));
        }
    }

    private void AddFall(TreeNodes nodes, TreeData tree)
    {
        Node3D pivot = new();
        nodes.Add(pivot);
        foreach (MultiMesh batch in _batches[nodes.Kind])
        {
            pivot.AddChild(new MeshInstance3D { Mesh = batch.Mesh });
        }

        // The tree tips over about the line on the ground that lies across the way it falls.
        Vector3 way = new(Mathf.Sin(tree.FallAngle), 0f, Mathf.Cos(tree.FallAngle));
        Vector3 axis = nodes.Holder.GlobalBasis.Inverse() * Vector3.Up.Cross(way);
        Tween tween = pivot.CreateTween();
        tween.SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.TweenMethod(Callable.From<float>(angle => pivot.Basis = new Basis(axis.Normalized(), angle)), 0f, Mathf.Pi * 0.48f, Woodland.FallSeconds);
    }

}
