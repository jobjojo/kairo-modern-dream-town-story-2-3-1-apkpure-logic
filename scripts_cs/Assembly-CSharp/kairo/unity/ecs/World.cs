using System;
using System.Collections.Generic;
using ecs;
using ext.bsp;
using java.io;
using kairo.unity.ui;

namespace kairo.unity.ecs;

public class World
{
	private MapComponent map_;

	private static World world_;

	private const int DEPTH_RATE = 10;

	private EntityManager entityManager_;

	private SystemManager systemManager_;

	private EventManager eventManager_;

	private bool isLoaded_;

	public List<Entity> visibleEntities_;

	public int lastDrawCounts_;

	public List<BspObject> visibleBspObjects_;

	public MapComponent map => null;

	public static World world => null;

	public EntityManager entityManager => null;

	public SystemManager systemManager => null;

	public EventManager eventManager => null;

	public bool isLoaded => false;

	static World()
	{
	}

	public static void RemoveEntityManager()
	{
	}

	public static void ResetWorld()
	{
	}

	public void AddEventHandler<T>(EventType eventType, EventHandler<T> handler)
	{
	}

	public void AddEventHandler<T1, T2>(EventType eventType, EventHandler<T1, T2> handler)
	{
	}

	public void RemoveEventHandler<T>(EventType eventType, EventHandler<T> handler)
	{
	}

	public void RemoveEventHandler<T1, T2>(EventType eventType, EventHandler<T1, T2> handler)
	{
	}

	public void Send<T>(EventType eventType, T e)
	{
	}

	public void Send<T1, T2>(EventType eventType, T1 e1, T2 e2)
	{
	}

	public Entity CreateCamera()
	{
		return null;
	}

	public Entity CreateMap(int width, int height, int sizeW, int sizeH, int stepX, int stepZ, Entity[][] mapChips = null)
	{
		return null;
	}

	public Entity CreateMapChip(int xi, int yi, int y, int res, int sebId, int sebLayer, int frame, int texId, int stepX, int stepZ, bool animation, int dataId, int extraDepth = 0)
	{
		return null;
	}

	public Entity CreateFurniture(int xi, int yi, int y, int res, int sebId, int texId, int stepX, int stepZ, bool animation, int dataId, int dir)
	{
		return null;
	}

	public Entity CreateNature(int xi, int yi, float y, int res, int sebId, int texId, int stepX, int stepZ, bool animation)
	{
		return null;
	}

	public Entity CreateWall(int xi, int yi, int y, int res, int sebId, int texId, int stepX, int stepZ, int dir)
	{
		return null;
	}

	public Entity CreateBarrier(int xi, int yi, int y, int res, int sebId, int frame, int texId, int stepX, int stepZ)
	{
		return null;
	}

	public Entity CreateEntranceDoor(int xi, int yi, int y, int res, int sebId, int frame, int texId, int stepX, int stepZ, int dir)
	{
		return null;
	}

	public Entity CreateHuman(int id, float x, float y, float z, int dir, bool isResident = true, bool isDraft = false, int img = -1)
	{
		return null;
	}

	public Entity CreateEventEnemy(int id, float x, float y, float z)
	{
		return null;
	}

	public Entity CreateAnimal(int dataId, float x, float y, float z, int dir, Entity human)
	{
		return null;
	}

	public Entity CreateBuilding(int xi, int yi, int y, int res, int sebId, int sebLayer, int texId, int stepX, int stepZ, bool animation, int dataId, int dir, bool night = false)
	{
		return null;
	}

	public Entity CreateSebImage(int xi, int yi, int res, int sebId, int sebFrame, int sebLayer = -1, int texId = -1, int addDepth = 0, int deleteTime = -1, bool uiDepth = true, bool draft = false)
	{
		return null;
	}

	public Entity CreateSebImage2(float x, float y, int xi, int yi, int res, int sebId, int sebFrame, int sebLayer = -1, int texId = -1, int addDepth = 0, int deleteTime = -1, bool uiDepth = true)
	{
		return null;
	}

	public Entity CreateEffect(float x, float y, float z, int type, int value, int res, int sebId, bool depth, bool loop, int maxFrame = 0, int value2 = 0, int valueType = 0, int frame = 0, int wait = 0, Entity posParent = null, int imgId = -1)
	{
		return null;
	}

	public Entity CreateCloud(int stx, int sty, int edx, int edy)
	{
		return null;
	}

	public Entity CreateBird(int stx, int sty, int spdx, int spdy, int number)
	{
		return null;
	}

	public Entity CreateHappeningChara(int imgId, int stx, int sty, int spdx, int spdy, int stayTime)
	{
		return null;
	}

	private Entity CreateShadow(Entity preant, int offsetX = 0, int offsetZ = 0, int size = 1, bool draft = true)
	{
		return null;
	}

	public Entity CreateVehicle(List<int[]> list, int dataId, Entity human)
	{
		return null;
	}

	public Entity CreateButton(int x, int y, int res, int sebId, int frame, int id, int value, bool dynamic, bool autoDestroy = true, int scale = 100, string text = null, int textOffsetX = 0, int textOffsetY = 0)
	{
		return null;
	}

	public Entity CreateFukidashi(Entity target, int fukiType, int fukidashiId, int maxFrame = 20, int wait = 0, int iconType = -1, int iconValue = -1)
	{
		return null;
	}

	public Entity CreateFukidashi(Entity target, int fukiType, string fukiText, int maxFrame = 20, int wait = 0, int iconType = -1, int iconValue = -1)
	{
		return null;
	}

	public Entity CreateFukidashi(Entity target, int fukiType, int maxFrame, int x, int y, int xi, int yi, int fukidashiId, string fukidashiStr, int wait, int iconType, int iconValue)
	{
		return null;
	}

	public Entity CreateTextImage(Entity target, int x, int y, int xi, int yi, int offsetX, int offsetY, int maxFrame, int res, int sebId, int sebFrame, string text, int textColor, int fontOffsetX = 0, int fontOffsetY = 0)
	{
		return null;
	}

	public Entity CreateDummyGround(int xi, int yi, int frameToDestroy)
	{
		return null;
	}

	public Entity CreateMoveEffectObject(int startXi, int startYi, int endXi, int endYi, int res, int sebId, int sebFrame, int maxFrame = 40)
	{
		return null;
	}

	public Entity CreateTrain(int x, int y, int z, int dir, int speed, int index)
	{
		return null;
	}

	public World(EntityManager entityManager)
	{
	}

	public void Init(ref int loadCnt)
	{
	}

	public Entity CreateEntity(int type = 0, bool isDraft = false)
	{
		return null;
	}

	public void DestroyEntity(Entity entity)
	{
	}

	public void DestroyEntities(IEnumerable<Entity> entities, Entity exclude = null)
	{
	}

	public World AddSystems(params BaseSystem[] systems)
	{
		return null;
	}

	public World AddSystem(BaseSystem system)
	{
		return null;
	}

	public T GetSystem<T>() where T : BaseSystem
	{
		return null;
	}

	public bool HasSystem(Type systemType)
	{
		return false;
	}

	public Subset GetSubSet(IFilter filter)
	{
		return null;
	}

	public void Update(int frameCount)
	{
	}

	public void LateUpdate()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void DynamicDraw(Graphics g)
	{
	}

	private void AddEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	private void AddEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	private void RemoveEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	private void RemoveEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	private void Send<T>(int eventType, T e)
	{
	}

	private void Send<T1, T2>(int eventType, T1 e1, T2 e2)
	{
	}

	public void EnableSystem<T>() where T : BaseSystem
	{
	}

	public void DisableSystem<T>() where T : BaseSystem
	{
	}

	public Entity GetEntity(long id)
	{
		return null;
	}

	public Entity GetEntitySafety(long id)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
