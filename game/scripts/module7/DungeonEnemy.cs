using Godot;

public partial class DungeonEnemy : CharacterBody2D
{
    public EnemyKind Kind { get; private set; }
    public EnemyState State { get; private set; } = EnemyState.Idle;
    public EnemyStats Stats { get; private set; }
    public int Health { get; private set; }
    public DungeonGame Game = null!;
    public Vector2 PatrolCenter;
    public float Telegraph { get; private set; }
    public int BossPhase => Kind == EnemyKind.Boss && Health <= Stats.Health / 2 ? 2 : 1;
    private float _stateTime;
    private float _attackCooldown;
    private float _lostTime;
    private float _pathTimer;
    private Vector2 _pathTarget;
    private Vector2 _knockback;
    private Godot.Collections.Array<Vector2I> _path = new();
    private int _pathIndex;
    private Polygon2D _visual = null!;
    private Polygon2D _warning = null!;
    private NavigationAgent2D _agent = null!;

    public void Initialize(DungeonGame game, EnemyKind kind, int depth, Vector2 position)
    {
        Game = game; Kind = kind; Stats = DungeonBalance.For(kind, depth, game.Difficulty);
        Health = Stats.Health; Position = position; PatrolCenter = position;
        CollisionLayer = 4; CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = kind == EnemyKind.Boss ? 10 : 5 } });
        _visual = new Polygon2D { Polygon = Square(kind == EnemyKind.Boss ? 12 : 6), Color = ColorFor(kind) };
        AddChild(_visual);
        if (kind == EnemyKind.Boss)
        {
            _visual.Visible = false;
            AddChild(new Sprite2D { Texture = GD.Load<Texture2D>("res://assets/module2/characters/explorer_32_armor.png"), Modulate = new Color("ef6883"), Scale = new Vector2(0.78f, 0.78f) });
        }
        _warning = new Polygon2D { Polygon = Square(kind == EnemyKind.Boss ? 18 : 10), Color = new Color(1, 0.18f, 0.12f, 0.35f), Visible = false, ZIndex = -1 };
        AddChild(_warning);
        _agent = new NavigationAgent2D { PathDesiredDistance = 4, TargetDesiredDistance = 8, AvoidanceEnabled = true, Radius = kind == EnemyKind.Boss ? 12 : 6, MaxSpeed = Stats.Speed };
        AddChild(_agent);
        _agent.VelocityComputed += safe => { if (State == EnemyState.Chase || State == EnemyState.Patrol) Velocity = safe; };
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Game == null || State == EnemyState.Death) return;
        float dt = (float)delta;
        _stateTime += dt; _attackCooldown = Mathf.Max(0, _attackCooldown - dt);
        if (State == EnemyState.Hurt)
        {
            Velocity = _knockback;
            _knockback = _knockback.MoveToward(Vector2.Zero, 180 * dt);
            MoveAndSlide();
            if (_stateTime > 0.22f) Change(EnemyState.Chase);
            return;
        }
        Vector2 toPlayer = Game.Player.GlobalPosition - GlobalPosition;
        float distance = toPlayer.Length();
        bool visible = distance < Stats.Detect && HasLineOfSight(Game.Map.Cell(GlobalPosition), Game.Map.Cell(Game.Player.GlobalPosition));
        if (visible) _lostTime = 0; else _lostTime += dt;
        if (State == EnemyState.Idle && _stateTime > 0.6f) Change(EnemyState.Patrol);
        if ((State == EnemyState.Idle || State == EnemyState.Patrol) && visible) Change(EnemyState.Chase);
        if (State == EnemyState.Chase && _lostTime > 2.5f) Change(EnemyState.Patrol);
        if (State == EnemyState.Chase && visible && distance < Stats.AttackRange && _attackCooldown <= 0) Change(EnemyState.Attack);

        if (State == EnemyState.Attack)
        {
            Velocity = Vector2.Zero;
            if (Telegraph <= 0) { Telegraph = Kind == EnemyKind.Boss ? 0.65f : 0.18f; _warning.Visible = true; }
            else
            {
                Telegraph -= dt;
                if (Telegraph <= 0)
                {
                    _warning.Visible = false;
                    Attack(toPlayer, distance);
                    _attackCooldown = Stats.Cooldown / (BossPhase == 2 ? 1.4f : 1f);
                    Change(EnemyState.Chase);
                }
            }
        }
        else if (State == EnemyState.Chase || State == EnemyState.Patrol)
        {
            Vector2 target = State == EnemyState.Chase ? Game.Player.GlobalPosition : PatrolTarget();
            if (_agent.TargetPosition.DistanceTo(target) > 7) _agent.TargetPosition = target;
            Vector2 navigationStep = _agent.GetNextPathPosition();
            Vector2 desired = NextStep(target);
            if (_agent.IsTargetReachable() && Game.Map.IsFloor(Game.Map.Cell(navigationStep)) && HasLineOfSight(Game.Map.Cell(GlobalPosition), Game.Map.Cell(navigationStep)))
                desired = (navigationStep - GlobalPosition).Normalized();
            // Local separation keeps groups from sitting on precisely the same cell.
            foreach (DungeonEnemy other in Game.Enemies)
                if (other != this && other.State != EnemyState.Death && GlobalPosition.DistanceTo(other.GlobalPosition) < 14)
                    desired += (GlobalPosition - other.GlobalPosition).Normalized() * 0.38f;
            Velocity = desired.Normalized() * Stats.Speed;
            // NavigationAgent2D provides an avoidance velocity; A* supplies the dungeon-wide route.
            _agent.Velocity = Velocity;
        }
        else Velocity = Vector2.Zero;
        MoveAndSlide();
    }

    private Vector2 PatrolTarget()
    {
        float angle = (_stateTime / 2.2f) + (int)Kind * 1.3f;
        Vector2 target = PatrolCenter + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 22;
        return Game.Map.IsFloor(Game.Map.Cell(target)) ? target : PatrolCenter;
    }

    private Vector2 NextStep(Vector2 target)
    {
        _pathTimer -= (float)GetPhysicsProcessDeltaTime();
        if (_pathTimer <= 0 || target.DistanceTo(_pathTarget) > 15)
        {
            _pathTarget = target; _pathTimer = 0.4f;
            Vector2I from = Game.Map.Cell(GlobalPosition), to = Game.Map.Cell(target);
            _path = Game.Map.IsFloor(from) && Game.Map.IsFloor(to) ? Game.PathGrid.GetIdPath(from, to) : new();
            _pathIndex = Math.Min(1, _path.Count - 1);
        }
        if (_path.Count == 0) return Vector2.Zero;
        Vector2 next = Game.Map.World(_path[_pathIndex]);
        if (GlobalPosition.DistanceTo(next) < 5 && _pathIndex < _path.Count - 1) next = Game.Map.World(_path[++_pathIndex]);
        return (next - GlobalPosition).Normalized();
    }

    private bool HasLineOfSight(Vector2I from, Vector2I to)
    {
        int steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)) * 2;
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = ((Vector2)from).Lerp((Vector2)to, steps == 0 ? 0 : (float)i / steps);
            if (!Game.Map.IsFloor(new Vector2I(Mathf.RoundToInt(point.X), Mathf.RoundToInt(point.Y)))) return false;
        }
        return true;
    }

    private void Attack(Vector2 toPlayer, float distance)
    {
        if (Kind == EnemyKind.Ranged || Kind == EnemyKind.Support || Kind == EnemyKind.Boss)
        {
            int count = Kind == EnemyKind.Boss ? (BossPhase == 2 ? 8 : 4) : 1;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = count == 1 ? toPlayer.Normalized() : Vector2.Right.Rotated(Mathf.Tau * i / count + (BossPhase == 2 ? _stateTime : 0));
                Game.SpawnProjectile(GlobalPosition, direction, Mathf.Max(1, Mathf.RoundToInt(Stats.Damage * Game.Difficulty)), Kind == EnemyKind.Boss);
            }
            if (Kind == EnemyKind.Support)
                foreach (DungeonEnemy ally in Game.Enemies)
                    if (ally != this && ally.State != EnemyState.Death && ally.GlobalPosition.DistanceTo(GlobalPosition) < 60) ally.Heal(3);
        }
        else if (distance < Stats.AttackRange + 5) Game.HurtPlayer(Mathf.Max(1, Mathf.RoundToInt(Stats.Damage * Game.Difficulty)));
    }

    public void Hurt(int damage, Vector2 source)
    {
        if (State == EnemyState.Death) return;
        Health = Math.Max(0, Health - damage);
        Game.ReportEnemyHit(GlobalPosition, Kind);
        if (Health == 0)
        {
            Change(EnemyState.Death);
            Game.EnemyDied(this);
            QueueFree();
            return;
        }
        _knockback = (GlobalPosition - source).Normalized() * (Kind == EnemyKind.Tank || Kind == EnemyKind.Boss ? 25 : 70);
        Change(EnemyState.Hurt);
    }
    public void Heal(int amount) => Health = Math.Min(Stats.Health, Health + Math.Max(0, amount));
    private void Change(EnemyState state) { State = state; _stateTime = 0; Telegraph = 0; _warning.Visible = false; }
    private static Vector2[] Square(float radius) => new[] { new Vector2(-radius, -radius), new Vector2(radius, -radius), new Vector2(radius, radius), new Vector2(-radius, radius) };
    private static Color ColorFor(EnemyKind kind) => kind switch
    {
        EnemyKind.Melee => new Color("da7067"), EnemyKind.Ranged => new Color("a87ac4"), EnemyKind.Fast => new Color("e7b95c"),
        EnemyKind.Tank => new Color("86929d"), EnemyKind.Support => new Color("65c6b2"), _ => new Color("e3507a")
    };
}
