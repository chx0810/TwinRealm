using Microsoft.Xna.Framework ;       // XNA核心框架，提供Vector2、Rectangle等
using Microsoft.Xna.Framework.Input ; // 输入处理，提供KeyboardState
using System.Collections.Generic ;     // 集合类，提供List<>

namespace 双生秘境.Managers ;          // 管理器命名空间

public class InteractionsManager       // 交互管理器类 - 管理游戏中所有交互逻辑
{
    // === 私有字段（内部状态）===
    private bool _isPressurePlateActive ;  // 压力板是否激活
    private bool _isDoorOpen ;             // 第一道门是否开启
    private bool _isDoor2Open ;            // 第二道门（激光门）是否开启
    private bool _isLeverOn ;              // 拉杆是否开启
    private bool _isGameWon ;              // 游戏是否胜利
    private bool _previousLeverState ;     // 上一帧的拉杆状态（用于检测状态变化）
    private bool _previousDoorOpen ;       // 上一帧的第一道门状态
    private bool _previousDoor2Open ;      // 上一帧的第二道门状态
    private int _collectedCount ;          // 已收集的物品数量
    
    // 交互元素的位置坐标
    private Vector2 _pressurePlatePosition ;  // 压力板位置
    private Vector2 _doorPosition ;           // 第一道门位置
    private Vector2 _door2Position ;          // 第二道门位置
    private Vector2 _leverPosition ;          // 拉杆位置
    private Vector2 _winZonePosition ;        // 胜利区域位置
    private bool _wasInteractKeyPressed ;     // 上一帧E键是否按下（用于检测按键事件）
    private const int REQUIRED_COLLECTIBLES = 3 ;  // 需要收集的物品数量常量
    
    // === 公开属性（可读写）===
    public bool IsDoorOpen                    // 第一道门状态属性
    { 
        get => _isDoorOpen ;                  // 获取当前状态
        set => _isDoorOpen = value ;          // 设置状态（外部可修改）
    }

    public bool IsDoor2Open                   // 第二道门状态属性
    { 
        get => _isDoor2Open ;                 // 获取当前状态
        set => _isDoor2Open = value ;         // 设置状态（外部可修改）
    }

    public bool IsLeverOn                     // 拉杆状态属性
    { 
        get => _isLeverOn ;                   // 获取当前状态
        set => _isLeverOn = value ;           // 设置状态（外部可修改）
    }

    public bool IsPressurePlateActive         // 压力板激活状态属性
    { 
        get => _isPressurePlateActive ;       // 获取当前状态
        set => _isPressurePlateActive = value ; // 设置状态（外部可修改）
    }

    public bool IsGameWon                     // 游戏胜利状态属性
    { 
        get => _isGameWon ;                   // 获取当前状态
        set => _isGameWon = value ;           // 设置状态（外部可修改）
    }
    
    public int CollectedCount => _collectedCount ;  // 已收集物品数量（只读）
    public List<Vector2> CollectiblePositions { get ; private set ; }  // 收集物位置列表（公开获取，但只能在类内修改）
    
    // === 构造函数 ===
    public InteractionsManager(
        Vector2 pressurePlatePosition ,        // 压力板初始位置
        Vector2 doorPosition ,                 // 第一道门初始位置
        Vector2 door2Position ,                // 第二道门初始位置
        Vector2 leverPosition ,                // 拉杆初始位置
        Vector2 winZonePosition ,              // 胜利区域初始位置
        List<Vector2> collectiblePositions)    // 收集物初始位置列表
    {
        // 初始化所有交互元素的位置
        _pressurePlatePosition = pressurePlatePosition ;
        _doorPosition = doorPosition ;
        _door2Position = door2Position ;
        _leverPosition = leverPosition ;
        _winZonePosition = winZonePosition ;
        
        // 初始化上一帧状态
        _previousLeverState = IsLeverOn ;      // 记录拉杆初始状态
        _previousDoorOpen = IsDoorOpen ;       // 记录第一道门初始状态
        _previousDoor2Open = IsDoor2Open ;     // 记录第二道门初始状态
        
        // 创建收集物位置的副本（避免外部修改影响内部数据）
        CollectiblePositions = new List<Vector2>(collectiblePositions) ;

        Reset() ;                              // 初始化所有状态
    }

    // === 主更新方法（每帧调用）===
    public void Update(Player player1 , Player player2 , Vector2 boxPosition , 
                      int boxWidth , int boxHeight , ref Vector2 boxVelocity ,  // ref: 直接修改箱子速度
                      KeyboardState keyboardState , bool isLaserHitTarget)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , boxWidth , boxHeight) ;  // 创建箱子碰撞矩形

        HandleLeverInteraction(player1Rect , player2Rect , keyboardState) ;       // 1. 处理拉杆交互
        HandlePressurePlateInteraction(player1Rect , player2Rect , boxRect) ;     // 2. 处理压力板交互
        HandleCollectiblesInteraction(player1Rect , player2Rect) ;                // 3. 处理收集物交互
        HandleWinCondition(player1Rect , player2Rect) ;                           // 4. 处理胜利条件

        if(isLaserHitTarget)  // 如果激光击中目标
        {
            _isDoor2Open = true ;  // 开启第二道门（激光控制的门）
        }

        // 保存当前状态，供下一帧比较
        _previousLeverState = IsLeverOn ;   // 保存拉杆状态
        _previousDoorOpen = IsDoorOpen ;    // 保存第一道门状态
        _previousDoor2Open = IsDoor2Open ;  // 保存第二道门状态
    }

    // === 拉杆交互处理方法 ===
    private void HandleLeverInteraction(Rectangle player1Rect , Rectangle player2Rect , KeyboardState keyboardState) 
    {
        Rectangle leverRectangle = new Rectangle((int)_leverPosition.X , (int)_leverPosition.Y , 20 , 60) ;  // 创建拉杆碰撞矩形（20x60）
        bool isInteractKeyPressed = keyboardState.IsKeyDown(Keys.E) ;  // 检测当前帧E键是否按下

        // 交互条件：玩家在拉杆范围内 + E键刚刚按下（防止长按重复触发）
        if((player1Rect.Intersects(leverRectangle) || player2Rect.Intersects(leverRectangle)) && isInteractKeyPressed && !_wasInteractKeyPressed)
        {
            _isLeverOn = !_isLeverOn ;  // 切换拉杆状态（开/关）
        }
        _wasInteractKeyPressed = isInteractKeyPressed ;  // 保存当前按键状态供下一帧使用
    }

    // === 压力板交互处理方法 ===
    private void HandlePressurePlateInteraction(Rectangle player1Rect , Rectangle player2Rect , Rectangle boxRect ) 
    {
        // 创建压力板碰撞矩形（扩大检测范围：120x30）
        Rectangle pressurePlateRectangle = new Rectangle((int)_pressurePlatePosition.X - 10 , (int)_pressurePlatePosition.Y - 5 , 120 , 30) ;
        bool boxOnPlate = boxRect.Intersects(pressurePlateRectangle) ;  // 检测箱子是否在压力板上

        // 条件：箱子在压力板上 + 已收集足够物品
        if(boxOnPlate && _collectedCount >= REQUIRED_COLLECTIBLES)
        {
            _isDoorOpen = true ;            // 开启第一道门
            _isPressurePlateActive = true ; // 激活压力板
        }
        else if(!boxOnPlate)  // 箱子离开压力板
        {
            _isPressurePlateActive = false ;  // 取消激活压力板
            // 注意：这里不关门，门保持开启状态
        }
    }

    // === 收集物交互处理方法 ===
    private void HandleCollectiblesInteraction(Rectangle player1Rect , Rectangle player2Rect)
    {
        // 倒序遍历收集物列表（便于安全删除）
        for(int i = CollectiblePositions.Count - 1 ; i >= 0 ; i--) 
        {
            Rectangle collectRect = new Rectangle((int)CollectiblePositions[i].X , (int)CollectiblePositions[i].Y , 20 , 20) ;  // 收集物碰撞矩形（20x20）
            
            // 检测玩家是否碰到收集物
            if(player1Rect.Intersects(collectRect) || player2Rect.Intersects(collectRect))
            {
                CollectiblePositions.RemoveAt(i) ;  // 移除收集物
                _collectedCount ++ ;                // 增加收集计数
            }
        }
    } 

    // === 胜利条件处理方法 ===
    private void HandleWinCondition(Rectangle player1Rect , Rectangle player2Rect)
    {
        Rectangle winZoneRectangle = new Rectangle((int)_winZonePosition.X , (int)_winZonePosition.Y , 60 , 60) ;  // 胜利区域碰撞矩形（60x60）
        
        // 胜利条件：双玩家都在胜利区域 + 两道门都开启
        if(player1Rect.Intersects(winZoneRectangle) && player2Rect.Intersects(winZoneRectangle) && _isDoorOpen && _isDoor2Open)
        {
            _isGameWon = true ;  // 游戏胜利
        }  
    }

    // === 处理门碰撞（物理阻挡）===
    public void HandleDoorCollision(Player player1 , Player player2 , Vector2 boxPosition , int boxWidth , int boxHeight , ref Vector2 boxVelocity) 
    {
        // 第一道门（压力板控制）
        if(!_isDoorOpen)  // 如果门关闭
        {
            Rectangle doorRect = new Rectangle((int)_doorPosition.X , (int)_doorPosition.Y , 30 , 100) ;  // 门碰撞矩形（30x100）
            BlockRightMovement(player1 , doorRect) ;   // 阻挡玩家1向右移动
            BlockRightMovement(player2 , doorRect) ;   // 阻挡玩家2向右移动
            BlockBoxRightMovement(boxPosition , boxWidth , boxHeight , ref boxVelocity , doorRect) ;  // 阻挡箱子向右移动
        }

        // 第二道门（激光控制）
        if(!_isDoor2Open)  // 如果门关闭
        {
            Rectangle door2Rect = new Rectangle((int)_door2Position.X , (int)_door2Position.Y , 30 , 100) ;  // 第二道门碰撞矩形
            BlockRightMovement(player1 , door2Rect) ;  // 阻挡玩家1
            BlockRightMovement(player2 , door2Rect) ;  // 阻挡玩家2  
            BlockBoxRightMovement(boxPosition , boxWidth , boxHeight , ref boxVelocity , door2Rect) ;  // 阻挡箱子
        }
    }

    // === 阻挡玩家向右移动的方法 ===
    private void BlockRightMovement(Player player , Rectangle doorRect) 
    {
        Rectangle playerRect = player.GetBounds() ;  // 获取玩家碰撞矩形
        
        // 条件：玩家碰到门 + 正在向右移动
        if(playerRect.Intersects(doorRect) && player.Velocity.X > 0) 
        {
            // 将玩家位置调整到门左侧
            player.Position = new Vector2(doorRect.Left - player.Texture.Width , player.Position.Y) ;
            
            // 重置水平速度（保留垂直速度）
            player.Velocity = new Vector2(0 , player.Velocity.Y) ;
        }
    }

    // === 阻挡箱子向右移动的方法 ===
    private void BlockBoxRightMovement(Vector2 boxPosition , int boxWidth , int boxHeight , ref Vector2 boxVelocity , Rectangle doorRect)
    {
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , boxWidth , boxHeight) ;  // 箱子碰撞矩形
        
        // 条件：箱子碰到门 + 正在向右移动
        if(boxRect.Intersects(doorRect) && boxVelocity.X > 0) 
        {
            boxPosition.X = doorRect.Left - boxWidth ;  // 将箱子位置调整到门左侧
            boxVelocity.X = 0 ;                         // 重置水平速度
        }
    }

    // === 重置所有状态 ===
    public void Reset() 
    {
        _isDoorOpen = false ;            // 关闭第一道门
        _isDoor2Open = false ;           // 关闭第二道门
        _isPressurePlateActive = false ; // 重置压力板
        _isLeverOn = true ;              // 默认拉杆开启（根据游戏设计）
        _isGameWon = false ;             // 重置胜利状态
        _collectedCount = 0 ;            // 重置收集计数
        
        // 注意：收集物位置需要在外部重置（因为使用副本）
    }

    // === 状态变化检测属性 ===
    public bool LeverJustSwitched => (IsLeverOn != _previousLeverState) ;  // 拉杆是否刚刚切换状态

    public bool DoorJustOpened =>  // 是否有门刚刚开启
        (IsDoorOpen && !_previousDoorOpen) ||  // 第一道门刚刚开启
        (IsDoor2Open && !_previousDoor2Open) ; // 第二道门刚刚开启
}