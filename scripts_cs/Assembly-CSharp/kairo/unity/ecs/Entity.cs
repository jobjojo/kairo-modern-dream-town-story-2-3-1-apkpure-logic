using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ecs;
using ext.bsp;
using ext.util;
using java.io;
using kairo.unity.ai.behaviortree;
using kairo.unity.math;
using parameter;

namespace kairo.unity.ecs;

public abstract class Entity
{
	public delegate void ComponentAddedEvent(Entity entity, int componentType, IComponent component);

	public delegate void ComponentRemovedEvent(Entity entity, int componentType, IComponent component);

	public delegate void ComponentChangedEvent(Entity entity, int componentType, IComponent oldComponent, IComponent newComponent);

	public class EqualityComparer : IEqualityComparer<Entity>
	{
		public static EqualityComparer instance_;

		static EqualityComparer()
		{
		}

		public bool Equals(Entity x, Entity y)
		{
			return false;
		}

		public int GetHashCode(Entity obj)
		{
			return 0;
		}
	}

	private static Stack<AIComponent> AIComponents_;

	private static Stack<AnimationComponent> animationComponent_;

	private static Stack<BuildingComponent> buildingComponents_;

	private static Stack<ButtonComponent> buttonComponents_;

	private static readonly Stack<CellComponent> cellComponents_;

	private static readonly Stack<AreaGroupComponent> areaGroupComponent_;

	private static Stack<ColorComponent> colorComponents_;

	private static readonly Stack<ConstructionComponent> constructionComponents_;

	private static readonly Stack<DepthComponent> depthComponents_;

	private static Stack<WithDestroyComponent> DestoryTogetherComponents_;

	private static Stack<DirectionComponent> directionComponents_;

	private static Stack<DirtyComponent> dirtyComponents_;

	private static Stack<EffectComponent> effectComponents_;

	private static Stack<EventEnemyComponent> EventEnemyComponent_;

	private static Stack<FollowComponent> followComponents_;

	private static Stack<FukidashiComponent> fukidashiComponents_;

	private static Stack<GarbageComponent> garbageComponents_;

	private static Stack<GaugeComponent> GaugeComponents_;

	private static Stack<HumanComponent> HumanComponents_;

	private static readonly Stack<ImageComponent> imageComponents_;

	private static readonly InvisibleComponent invisibleComponent_;

	private static readonly Stack<MapChipComponent> mapChipComponents_;

	private static Stack<MapChipRectComponent> MapChipRectComponents_;

	private static readonly MapComponent mapComponent_;

	private static Stack<ModifyAnimationComponent> ModifyAnimationComponents_;

	private static Stack<MonsterComponent> monsterComponents_;

	private static Stack<MoveEffectObjectComponent> MoveEffectObjectComponents_;

	private static readonly NatureComponent natureComponent_;

	private static Stack<OwnerPlayerComponent> ownerPlayerComponents_;

	private static readonly Stack<ParameterComponent> parameterComponents_;

	private static Stack<PositionComponent> positionComponents_;

	private static Stack<QueueComponent> QueueComponents_;

	private static Stack<RandomWalkComponent> randomWalkComponents_;

	private static Stack<ResidentComponent> residentComponents_;

	private static Stack<ScaleRectComponent> ScaleRectComponents_;

	private static Stack<SebComponent> sebComponents_;

	private static Stack<SpeedComponent> speedComponents_;

	public static readonly SyncAnimationComponent syncAnimationComponent_;

	private static readonly Stack<TerritoryComponent> TerritoryComponents_;

	private static readonly Stack<TrainComponent> trainComponents_;

	private static Stack<VehicleComponent> vehicleComponents_;

	private static readonly VisibleComponent visibleComponent_;

	public const int FLAG_NOT_SERIALIZE = 1;

	[CompilerGenerated]
	private ComponentAddedEvent m_OnComponentAdded;

	[CompilerGenerated]
	private ComponentRemovedEvent m_OnComponentRemoved;

	[CompilerGenerated]
	private ComponentChangedEvent m_OnComponentChanged;

	protected long id_;

	protected bool isDestroyed_;

	protected EntityManager entityManager_;

	protected int flag_;

	public AIComponent ai => null;

	public bool hasAI => false;

	public AnimationComponent animation => null;

	public bool hasAnimation => false;

	public BuildingComponent building => null;

	public bool hasBuilding => false;

	public ButtonComponent button => null;

	public bool hasButton => false;

	public CellComponent cell => null;

	public bool hasCell => false;

	public AreaGroupComponent areaGroup => null;

	public bool hasAreaGroup => false;

	public ColorComponent color => null;

	public bool hasColor => false;

	public ConstructionComponent construction => null;

	public bool hasConstruction => false;

	public DepthComponent depth => null;

	public bool hasDepth => false;

	public WithDestroyComponent WithDestroy => null;

	public bool hasDestoryTogether => false;

	public DirectionComponent direction => null;

	public bool hasDirection => false;

	public DirtyComponent dirty => null;

	public EffectComponent effect => null;

	public bool hasEffect => false;

	public EventEnemyComponent eventEnemy => null;

	public bool hasEventEnemy => false;

	public FollowComponent follow => null;

	public bool hasFollow => false;

	public FukidashiComponent fukidashi => null;

	public bool hasFukidashi => false;

	public GarbageComponent garbage => null;

	public bool hasGarbage => false;

	public GaugeComponent gauge => null;

	public bool hasGauge => false;

	public HumanComponent human => null;

	public bool hasHuman => false;

	public ImageComponent image => null;

	public bool hasImage => false;

	public InvisibleComponent invisible => null;

	public bool hasInvisible => false;

	public MapChipComponent mapChip => null;

	public bool hasMapChip => false;

	public MapChipRectComponent mapChipRect => null;

	public bool hasMapChipRect => false;

	public MapComponent map => null;

	public ModifyAnimationComponent modifyAnimation => null;

	public bool hasModifyAnimation => false;

	public MonsterComponent monster => null;

	public bool hasMonster => false;

	public MoveEffectObjectComponent moveEffectObject => null;

	public bool hasMoveEffectObject => false;

	public NatureComponent nature => null;

	public bool hasNature => false;

	public OwnerPlayerComponent ownerPlayer => null;

	public bool hasOwnerPlayer => false;

	public ParameterComponent parameter => null;

	public bool hasParameter => false;

	public PositionComponent position => null;

	public bool hasPosition => false;

	public QueueComponent queue => null;

	public bool hasQueue => false;

	public RandomWalkComponent randomWalk => null;

	public bool hasRandomWalk => false;

	public ResidentComponent resident => null;

	public bool hasResident => false;

	public ScaleRectComponent scaleRect => null;

	public bool hasScaleRect => false;

	public SebComponent seb => null;

	public bool hasSeb => false;

	public SpeedComponent speed => null;

	public bool hasSpeed => false;

	public SyncAnimationComponent syncAnimation => null;

	public bool hasSyncAnimation => false;

	public TerritoryComponent territory => null;

	public bool hasTerritory => false;

	public TrainComponent train => null;

	public bool hasTrain => false;

	public VehicleComponent vehicle => null;

	public bool hasVehicle => false;

	public VisibleComponent visible => null;

	public bool hasVisible => false;

	public long id => 0L;

	public bool isDraft => false;

	public bool isDestroyed => false;

	public abstract int type { get; }

	public event ComponentAddedEvent OnComponentAdded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event ComponentRemovedEvent OnComponentRemoved
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event ComponentChangedEvent OnComponentChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Entity AddAI(BehaviorTree behaviorTree, Blackboard blackboard = null)
	{
		return null;
	}

	public Entity RemoveAI()
	{
		return null;
	}

	public Entity AddAnimation(int speed = 1, int startSebFrame = 0, int endSebFrame = -1, bool loopStop = false, bool animeStop = false)
	{
		return null;
	}

	public Entity RemoveAnimation()
	{
		return null;
	}

	public Entity AddBuilding()
	{
		return null;
	}

	public Entity RemoveBuilding()
	{
		return null;
	}

	public Entity AddButton(int id = 0, int value = 0, bool dynamic = false, bool autoDestroy = true, int scale = 100, string text = null, int textOffsetX = 0, int textOffsetY = 0)
	{
		return null;
	}

	public Entity RemoveButton()
	{
		return null;
	}

	public Entity AddCell(int xi = 0, int yi = 0, Entity parent = null, BspObject bspObject = null)
	{
		return null;
	}

	public Entity RemoveCell()
	{
		return null;
	}

	public Entity ChangeCell(int xi = 0, int yi = 0, Entity parent = null, List<Entity> children = null)
	{
		return null;
	}

	public Entity AddAreaGroup(int groupId)
	{
		return null;
	}

	public Entity RemoveAreaGroup()
	{
		return null;
	}

	public Entity AddColor(int r = 0, int g = 0, int b = 0, int a = 255)
	{
		return null;
	}

	public Entity RemoveColor()
	{
		return null;
	}

	public Entity AddConstruction(int mapChipDataId = 0, int dir = 0, List<Vector2D<int>> range = null, List<int> oldMapChipDataIds = null, int buildType = 0, long startValue = 0L, long endValue = 0L, int sebId = 0, int sebRes = 0, int sebFrame = 0, int sebLayer = -1, int overrideUnitWidht = -1, int overrideUnitHeight = -1, bool gradeUp = false, int passingValue = 0)
	{
		return null;
	}

	public Entity RemoveConstruction()
	{
		return null;
	}

	public Entity AddDepth(int depth = 0, int extra = 0)
	{
		return null;
	}

	public Entity RemoveDepth()
	{
		return null;
	}

	public Entity AddDestoryTogether(Entity parent)
	{
		return null;
	}

	public Entity RemoveDestoryTogether()
	{
		return null;
	}

	public Entity AddDirection(int dir = 0)
	{
		return null;
	}

	public Entity RemoveDirection()
	{
		return null;
	}

	public Entity AddDirty()
	{
		return null;
	}

	public Entity RemoveDirty()
	{
		return null;
	}

	public Entity AddEffect(int type, int value, bool depth, int frame = 0, int maxFrame = 0, int value2 = 0, int valueType = 0, int wait = 0, Entity posParent = null)
	{
		return null;
	}

	public Entity RemoveEffect()
	{
		return null;
	}

	public Entity AddEventEnemy(int id)
	{
		return null;
	}

	public Entity RemoveEventEnemy()
	{
		return null;
	}

	public Entity AddFollow(Entity target = null)
	{
		return null;
	}

	public Entity RemoveFollow()
	{
		return null;
	}

	public Entity AddFukidashi(int id, string text, int type, int offsetX, int offsetY, Entity parent, int frameMax, int textColor, int fontOffsetX = 0, int fontOffsetY = 0, int wait = 0, int iconType = -1, int iconValue = -1)
	{
		return null;
	}

	public Entity RemoveFukidashi()
	{
		return null;
	}

	public Entity AddGarbage(int frameToDestroy)
	{
		return null;
	}

	public Entity RemoveGarbage()
	{
		return null;
	}

	public Entity AddGauge(int type, int fromPoint, int toPoint, int maxPoint, Entity parent, int frameMax)
	{
		return null;
	}

	public Entity RemoveGauge()
	{
		return null;
	}

	public Entity AddHuman(int id, int[] frontResIds = null, int[] frontImgIds = null, int[] backResIds = null, int[] backImgIds = null, List<Entity> buildingsInRangeCache = null)
	{
		return null;
	}

	public Entity RemoveHuman()
	{
		return null;
	}

	public Entity InitScript()
	{
		return null;
	}

	public Entity AddImage(int texId, int resId = -1, int texU = -1, int texV = -1, int texW = -1, int texH = -1)
	{
		return null;
	}

	public Entity AddImage(int[] texIds, int[] resId = null)
	{
		return null;
	}

	public Entity AddImage(int[] texIds, int[] resIds, int[] texU, int[] texV, int[] texW, int[] texH)
	{
		return null;
	}

	public Entity RemoveImage()
	{
		return null;
	}

	public Entity AddInvisible()
	{
		return null;
	}

	public Entity RemoveInvisible()
	{
		return null;
	}

	public Entity AddMapChip(int dataId = 0)
	{
		return null;
	}

	public Entity RemoveMapChip()
	{
		return null;
	}

	public Entity AddMapChipRect(int xi = 0, int yi = 0, int width = 0, int height = 0)
	{
		return null;
	}

	public Entity RemoveMapChipRect()
	{
		return null;
	}

	public Entity AddMap(int width = 0, int height = 0, int sizeW = 0, int sizeH = 0, int stepX = 0, int stepZ = 0, Entity[][] mapChips = null)
	{
		return null;
	}

	public Entity RemoveMap()
	{
		return null;
	}

	public Entity AddModifyAnimation(ModifyAnimationComponent.Type type = ModifyAnimationComponent.Type.Pop, float x = 0f, float y = 0f, float z = 0f, float scaleX = 1f, float scaleY = 1f, int angle = 0, int frame = 0, int maxFrame = 0, int anchor = 0, bool destroy = false)
	{
		return null;
	}

	public Entity RemoveModifyAnimation()
	{
		return null;
	}

	public Entity AddMonster(int id, Entity parent)
	{
		return null;
	}

	public Entity RemoveMonster()
	{
		return null;
	}

	public Entity AddMoveEffectObject(int effectType, int moveType, Vector2D<int> start, Vector2D<int> end, int endFrame)
	{
		return null;
	}

	public Entity RemoveMoveEffectObject()
	{
		return null;
	}

	public Entity AddNature()
	{
		return null;
	}

	public Entity RemoveNature()
	{
		return null;
	}

	public Entity AddOwnerPlayer(string friendid, string name, int area)
	{
		return null;
	}

	public Entity RemoveOwnerPlayer()
	{
		return null;
	}

	public Entity AddParameter(ParamSet paramSet)
	{
		return null;
	}

	public Entity RemoveParameter()
	{
		return null;
	}

	public Entity AddPosition(float x = 0f, float y = 0f, float z = 0f, Entity parent = null)
	{
		return null;
	}

	public Entity RemovePosition()
	{
		return null;
	}

	public Entity AddQueue(int qId, int qType, int qXi, int qYi, int qWait = -1, int qDir = -1, int qIndex = -1, bool queueing = false)
	{
		return null;
	}

	public Entity RemoveQueue()
	{
		return null;
	}

	public Entity AddRandomWalk(int maxInterval = 400, bool stop = true, Rect rect = null)
	{
		return null;
	}

	public Entity RemoveRandomWalk()
	{
		return null;
	}

	public Entity AddResident(Entity town, Entity land = null)
	{
		return null;
	}

	public Entity RemoveResident()
	{
		return null;
	}

	public Entity AddScaleRect(int width, int height, int angle)
	{
		return null;
	}

	public Entity AddScaleRect(Entity e)
	{
		return null;
	}

	public Entity RemoveScaleRect()
	{
		return null;
	}

	public Entity AddSeb(int res, int id, int frame = 0, int layer = -1)
	{
		return null;
	}

	public Entity AddSeb(int res, int id, int frame, int[] layers, int maxFrame = -1)
	{
		return null;
	}

	public Entity RemoveSeb()
	{
		return null;
	}

	public Entity AddSpeed(float vx = 0f, float vy = 0f, float vz = 0f, Entity parent = null)
	{
		return null;
	}

	public Entity RemoveSpeed()
	{
		return null;
	}

	public Entity AddSyncAnimation()
	{
		return null;
	}

	public Entity RemoveSyncAnimation()
	{
		return null;
	}

	public Entity AddTerritory(List<int> mapChipDataIds = null)
	{
		return null;
	}

	public Entity RemoveTerritory()
	{
		return null;
	}

	public Entity AddTrain(int index, int state = 0, int frame = 0)
	{
		return null;
	}

	public Entity AddVehicle(int dataId, List<int[]> scr, Entity rider = null, int frame = 0)
	{
		return null;
	}

	public Entity RemoveVehicle()
	{
		return null;
	}

	public Entity AddVisible()
	{
		return null;
	}

	public Entity RemoveVisible()
	{
		return null;
	}

	internal Entity(long id, EntityManager entityManager)
	{
	}

	public void Destroy()
	{
	}

	internal void DisposeEvents()
	{
	}

	internal Entity Reuse(long id)
	{
		return null;
	}

	public abstract Entity Add(int componentType, IComponent component);

	public abstract Entity RemoveAll();

	public abstract Entity Remove(int componentType);

	public abstract Entity Change(int componentType, IComponent newComponent);

	public virtual bool Contains(int componentType)
	{
		return false;
	}

	public virtual bool ContainsAll(params int[] componentTypes)
	{
		return false;
	}

	public virtual bool ContainsAny(params int[] componentTypes)
	{
		return false;
	}

	public abstract IComponent GetComponent(int componentType);

	public Entity Clone(bool isDraft = false)
	{
		return null;
	}

	protected abstract void CopyComponents(Entity clone, Entity entity);

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public abstract void SerializeComponents(OutputStream stream);

	public abstract void DeserializeComponents(InputStream stream);

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnDeserializedComponents()
	{
	}

	protected void OnAddComponent(int componentType, IComponent component)
	{
	}

	protected void OnRemoveComponent(int componentType, IComponent component)
	{
	}

	protected void OnChangeComponent(int componentType, IComponent oldComponent, IComponent newComponent)
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}
}
