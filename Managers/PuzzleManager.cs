using Microsoft.Xna.Framework ;      // XNA核心框架，提供Vector2、GameTime等
using Microsoft.Xna.Framework.Input ; // 输入处理，提供KeyboardState
using System ;                       // 系统基础命名空间
using System.Collections.Generic ;   // 集合类，提供List<>

namespace 双生秘境.Managers ;         // 管理器命名空间

public class PuzzleManager           // 谜题管理器类 - 管理激光、传送门、移动平台等复杂谜题
{
    // === 镜面系统字段 ===
    private Vector2 _mirrorPosition ;        // 镜子的位置坐标
    private float _mirrorRotation ;          // 镜子的旋转角度（弧度）
    private Vector2 _mirrorSwitchPosition ;  // 镜子开关的位置
    private bool _isMirrorSwitchActive ;     // 镜子开关是否激活（玩家是否在开关旁）
    private bool _wasQKeyPressed ;           // 上一帧Q键是否按下（用于检测按键事件）
    
    // === 激光系统字段 ===
    private Vector2 _laserStartPosition ;    // 激光发射起点位置
    private Vector2 _laserEndPosition ;      // 激光结束位置（计算得出）
    private Vector2 _laserTargetPosition ;   // 激光需要击中的目标位置
    private bool _isLaserOn ;                // 激光是否开启（玩家是否在激光开关旁）
    private bool _isLaserHitTarget ;         // 激光是否击中目标
    
    // === 传送门系统字段 ===
    private float _portalCooldown ;          // 传送冷却时间（防止连续传送）
    private Vector2 _bluePortal1Position ;   // 蓝色传送门1位置
    private Vector2 _bluePortal2Position ;   // 蓝色传送门2位置
    private Vector2 _orangePortal1Position ; // 橙色传送门1位置
    private Vector2 _orangePortal2Position ; // 橙色传送门2位置
    
    // === 移动平台字段 ===
    private Vector2 _movingPlatformPosition ;  // 移动平台当前位置
    private Vector2 _movingPlatformStart ;     // 移动平台起点位置
    private Vector2 _movingPlatformEnd ;       // 移动平台终点位置
    private float _movingPlatformSpeed ;       // 移动平台速度
    private bool _movingPlatformMovingRight ;  // 移动平台是否向右移动
    
    // === 陷阱系统字段 ===
    private Vector2 _spikePosition ;          // 陷阱（尖刺）位置
    
    // === 游戏环境字段 ===
    private int _screenWidth ;                // 屏幕宽度
    private int _screenHeight ;               // 屏幕高度
    private int _wallThickness ;              // 墙壁厚度
    private List<Rectangle> _allPlatforms ;   // 所有平台列表（用于激光碰撞检测）
    
    // === 构造函数 ===
    public PuzzleManager(
        int screenWidth ,                     // 屏幕宽度
        int screenHeight ,                    // 屏幕高度
        int wallThickness ,                   // 墙壁厚度
        
        Vector2 mirrorPos ,                   // 镜子初始位置
        Vector2 mirrorSwitchPos ,             // 镜子开关位置
        Vector2 laserStartPos ,               // 激光起点位置
        Vector2 laserTargetPos ,              // 激光目标位置
        
        Vector2 bluePortal1Pos ,              // 蓝传送门1位置
        Vector2 bluePortal2Pos ,              // 蓝传送门2位置
        Vector2 orangePortal1Pos ,            // 橙传送门1位置
        Vector2 orangePortal2Pos ,            // 橙传送门2位置
        
        Vector2 movingPlatformStartPos ,      // 移动平台起点
        Vector2 movingPlatformEndPos ,        // 移动平台终点
        
        Vector2 spikePos ,                    // 陷阱位置
        List<Rectangle> allPlatforms = null)  // 所有平台列表（可选参数，默认为空）
    {
        // 初始化游戏环境参数
        _screenWidth = screenWidth ;
        _screenHeight = screenHeight ;
        _wallThickness = wallThickness ;
        
        // 初始化镜面系统
        _mirrorPosition = mirrorPos ;
        _mirrorSwitchPosition = mirrorSwitchPos ;
        _laserStartPosition = laserStartPos ;
        _laserTargetPosition = laserTargetPos ;
        
        // 初始化传送门系统
        _bluePortal1Position = bluePortal1Pos ;
        _bluePortal2Position = bluePortal2Pos ;
        _orangePortal1Position = orangePortal1Pos ;
        _orangePortal2Position = orangePortal2Pos ;
        
        // 初始化移动平台
        _movingPlatformPosition = movingPlatformStartPos ;
        _movingPlatformStart = movingPlatformStartPos ;
        _movingPlatformEnd = movingPlatformEndPos ;
        _movingPlatformSpeed = 1.5f ;              // 默认速度1.5像素/帧
        _movingPlatformMovingRight = true ;      // 初始向右移动
        
        // 初始化陷阱
        _spikePosition = spikePos ;
        
        // 初始化状态值
        _mirrorRotation = 0.8f ;                // 镜子初始旋转角度
        _isLaserHitTarget = false ;             // 激光未击中目标
        _portalCooldown = 0f ;                  // 传送冷却时间为0
        _isLaserOn = false ;                    // 激光默认关闭
        _isMirrorSwitchActive = false ;         // 镜子开关默认未激活
        _wasQKeyPressed = false ;               // Q键未按下
        
        // 初始化平台列表（如果传入为空则创建新列表）
        _allPlatforms = allPlatforms ?? new List<Rectangle>() ;
    }
    
    // === 主更新方法（每帧调用）===
    public void Update(Player player1 , Player player2 , GameTime gameTime , 
                      KeyboardState keyboardState , bool isLeverOn ,
                      SoundManager soundManager = null ,           // 音效管理器（可选）
                      Action resetLevelCallback = null)           // 重置关卡回调（可选）
    {
        // 处理所有谜题逻辑
        HandleLaserMirror(player1 , player2 , keyboardState , soundManager) ;  // 1. 激光镜面系统
        HandlePortalTeleport(player1 , player2 , gameTime , isLeverOn) ;        // 2. 传送门系统
        HandleMovingPlatform(player1 , player2) ;                              // 3. 移动平台系统
        HandleSpikeTrap(player1 , player2 , resetLevelCallback) ;              // 4. 陷阱系统
    }
    
    // === 激光镜面系统处理方法 ===
    private void HandleLaserMirror(Player player1 , Player player2 , KeyboardState keyboardState , SoundManager soundManager = null)
    {
        bool wasHitBefore = _isLaserHitTarget ;  // 保存之前的命中状态（用于音效触发）
        
        // 检测玩家是否在镜子开关旁
        Rectangle mirrorSwitchRect = new Rectangle((int)_mirrorSwitchPosition.X , (int)_mirrorSwitchPosition.Y , 30 , 30) ;
        _isMirrorSwitchActive = player1.GetBounds().Intersects(mirrorSwitchRect) || 
                                player2.GetBounds().Intersects(mirrorSwitchRect) ;
        
        // 检测Q键是否按下
        bool isQKeyPressed = keyboardState.IsKeyDown(Keys.Q) ;
        
        // 如果Q键刚刚按下且玩家在开关旁
        if(isQKeyPressed && !_wasQKeyPressed)
        {
            if(_isMirrorSwitchActive)  // 确保玩家在开关旁
            {
                _mirrorRotation += 0.3f ;  // 旋转镜子
                if(_mirrorRotation > MathHelper.Pi)  // 限制在0-π之间
                {
                    _mirrorRotation = 0f ;  // 归零
                }
            }
        }
        
        _wasQKeyPressed = isQKeyPressed ;  // 保存按键状态供下一帧使用
        
        // 检测玩家是否在激光开关旁
        Rectangle laserSwitchRect = new Rectangle((int)_laserStartPosition.X - 10 , (int)_laserStartPosition.Y - 10 , 40 , 40) ;
        _isLaserOn = player1.GetBounds().Intersects(laserSwitchRect) || 
                     player2.GetBounds().Intersects(laserSwitchRect) ;
        
        // 如果激光开启
        if(_isLaserOn)
        {
            // 计算入射激光方向（从起点到镜子）
            Vector2 laserDir = Vector2.Normalize(_mirrorPosition - _laserStartPosition) ;
            
            // 计算镜子的法线向量（垂直方向）
            Vector2 normal = new Vector2((float)Math.Cos(_mirrorRotation + MathHelper.PiOver2) , (float)Math.Sin(_mirrorRotation + MathHelper.PiOver2)) ;
            
            // 计算反射方向（反射公式：R = I - 2*(I·N)*N）
            Vector2 reflectDir = laserDir - 2 * Vector2.Dot(laserDir , normal) * normal ;
            
            // 计算激光路径
            Vector2 laserEnd = _mirrorPosition ;  // 从镜子开始
            bool hitSomething = false ;           // 是否击中了物体
            float maxDistance = 1000f ;           // 最大检测距离
            float step = 5f ;                     // 检测步长
            
            // 逐段检测激光路径
            for(float distance = 0 ; distance < maxDistance ; distance += step)
            {
                laserEnd = _mirrorPosition + reflectDir * distance ;  // 计算当前检测点
                
                // 检测是否击中目标
                Rectangle targetRect = new Rectangle((int)_laserTargetPosition.X , (int)_laserTargetPosition.Y , 60 , 30) ;
                if(Components.PhysicsHelper.LineIntersectsRect(_mirrorPosition , laserEnd , targetRect))
                {
                    _isLaserHitTarget = true ;  // 标记命中目标
                    hitSomething = true ;       // 标记击中了物体
                    _laserEndPosition = laserEnd ;  // 记录激光终点
                    
                    // 如果之前未命中，现在命中了，播放音效
                    if(!wasHitBefore && soundManager != null)
                    {
                        soundManager.PlayDoorOpen() ;  // 播放开门音效
                    } 
                    
                    break ;  // 已命中目标，停止检测
                }
                
                // 检测是否击中平台
                foreach(Rectangle platform in _allPlatforms)
                {
                    if(Components.PhysicsHelper.LineIntersectsRect(_mirrorPosition , laserEnd , platform))
                    {
                        hitSomething = true ;       // 标记击中了物体
                        _isLaserHitTarget = false ; // 未命中目标（击中的是平台）
                        _laserEndPosition = laserEnd ;  // 记录激光终点
                        break ;
                    }
                }
                if(hitSomething) break ;  // 已击中物体，停止检测
                
                // 检测是否超出屏幕边界
                if(laserEnd.X < 0 || laserEnd.X > _screenWidth || laserEnd.Y < 0 || laserEnd.Y > _screenHeight)
                {
                    hitSomething = true ;       // 标记击中了物体（屏幕边界）
                    _isLaserHitTarget = false ; // 未命中目标
                    _laserEndPosition = laserEnd ;  // 记录激光终点
                    break ;
                } 
            }
            
            // 如果没有击中任何物体
            if(!hitSomething)
            {
                _laserEndPosition = _mirrorPosition + reflectDir * maxDistance ;  // 激光延伸到最大距离
                _isLaserHitTarget = false ;  // 未命中目标
            }
        }
        else  // 激光未开启
        {
            _isLaserHitTarget = false ;  // 未命中目标
        }
    }
    
    // === 传送门处理方法 ===
    private void HandlePortalTeleport(Player player1 , Player player2 , GameTime gameTime , bool isLevelOn)
    {
        // 处理传送冷却时间
        if(_portalCooldown > 0f)
        {
            _portalCooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds ;  // 减少冷却时间
        }
        
        // 如果拉杆关闭（传送门不工作）
        if(!isLevelOn)
        {
            return ;  // 直接返回，不处理传送
        }
        
        // 创建传送门的碰撞矩形（10x60像素）
        Rectangle blue1Rect = new Rectangle((int)_bluePortal1Position.X , (int)_bluePortal1Position.Y , 10 , 60) ;
        Rectangle blue2Rect = new Rectangle((int)_bluePortal2Position.X , (int)_bluePortal2Position.Y , 10 , 60) ;
        Rectangle orange1Rect = new Rectangle((int)_orangePortal1Position.X , (int)_orangePortal1Position.Y , 10 , 60) ;
        Rectangle orange2Rect = new Rectangle((int)_orangePortal2Position.X , (int)_orangePortal2Position.Y , 10 , 60) ;
        
        // 处理两个玩家的传送
        HandlePlayerPortalTeleport(player1 , blue1Rect , blue2Rect , orange1Rect , orange2Rect) ;
        HandlePlayerPortalTeleport(player2 , blue1Rect , blue2Rect , orange1Rect , orange2Rect) ;
    }
    
    // === 单个玩家传送处理方法 ===
    private void HandlePlayerPortalTeleport(Player player , Rectangle blue1Rect , Rectangle blue2Rect , 
                                          Rectangle orange1Rect , Rectangle orange2Rect)
    {
        Rectangle playerRect = player.GetBounds() ;  // 获取玩家碰撞矩形
        
        // 进入蓝色传送门1 -> 传送到蓝色传送门2
        if(playerRect.Intersects(blue1Rect) && _portalCooldown <= 0f)  // 冷却时间为0才能传送
        {
            player.Position = _bluePortal2Position + new Vector2(15 , 10) ;  // 传送并轻微偏移防止卡顿
            _portalCooldown = 0.5f ;  // 设置0.5秒冷却时间
        }
        // 进入蓝色传送门2 -> 传送到蓝色传送门1
        else if(playerRect.Intersects(blue2Rect) && _portalCooldown <= 0f)
        {
            player.Position = _bluePortal1Position + new Vector2(15 , 10) ;  // 传送并轻微偏移
            _portalCooldown = 0.5f ;  // 设置冷却时间
        }
        // 进入橙色传送门1 -> 传送到橙色传送门2
        else if(playerRect.Intersects(orange1Rect) && _portalCooldown <= 0f)
        {
            player.Position = _orangePortal2Position + new Vector2(15 , 10) ;  // 传送并轻微偏移
            _portalCooldown = 0.5f ;  // 设置冷却时间
        }
        // 进入橙色传送门2 -> 传送到橙色传送门1
        else if(playerRect.Intersects(orange2Rect) && _portalCooldown <= 0f)
        {
            player.Position = _orangePortal1Position + new Vector2(15 , 10) ;  // 传送并轻微偏移
            _portalCooldown = 0.5f ;  // 设置冷却时间
        }
    }
    
    // === 移动平台处理方法 ===
    private void HandleMovingPlatform(Player player1 , Player player2)
    {
        // 根据移动方向更新平台位置
        if(_movingPlatformMovingRight)  // 向右移动
        {
            _movingPlatformPosition.X += _movingPlatformSpeed ;  // 向右移动
            if(_movingPlatformPosition.X >= _movingPlatformEnd.X)  // 到达右边界
               _movingPlatformMovingRight = false ;  // 切换为向左移动
        }
        else  // 向左移动
        {
            _movingPlatformPosition.X -= _movingPlatformSpeed ;  // 向左移动
            if(_movingPlatformPosition.X <= _movingPlatformStart.X)   // 到达左边界
                _movingPlatformMovingRight = true ;  // 切换为向右移动
        }
        
        // 处理玩家与移动平台的碰撞
        Rectangle movingPlatformRect = new Rectangle((int)_movingPlatformPosition.X , (int)_movingPlatformPosition.Y , 100 , 20) ;
        Components.PhysicsHelper.HandleMovingPlatformCollision(player1 , player1.GetBounds() , 
            movingPlatformRect) ;  // 玩家1碰撞检测
        Components.PhysicsHelper.HandleMovingPlatformCollision(player2 , player2.GetBounds() , 
            movingPlatformRect) ;  // 玩家2碰撞检测
    }
    
    // === 陷阱系统处理方法 ===
    private void HandleSpikeTrap(Player player1 , Player player2 , Action resetLevelCallback)
    {
        if(resetLevelCallback == null) return ;  // 如果没有重置回调，直接返回
        
        // 创建陷阱碰撞矩形
        Rectangle spikeRect = new Rectangle((int)_spikePosition.X , (int)_spikePosition.Y , 100 , 10) ;
        
        // 检测玩家是否碰到陷阱
        if(player1.GetBounds().Intersects(spikeRect) || player2.GetBounds().Intersects(spikeRect))
        {
            resetLevelCallback() ;  // 调用重置关卡的回调函数
        }
    }
    
    // === 完全重置方法（重置所有元素）===
    public void ResetFull(Player player1 , Player player2 , 
                    ref Vector2 boxPosition , ref Vector2 boxVelocity ,
                    ref Vector2 hoverLeftPlatformPosition , ref Vector2 hoverRightPlatformPosition ,
                    Vector2 hoverLeftPlatformStart , Vector2 hoverRightPlatformStart)
    {
        // 重置玩家1位置（屏幕左侧）
        player1.Position = new Vector2(50 , _screenHeight - _wallThickness - 70) ;
        player1.Velocity = Vector2.Zero ;
        
        // 重置玩家2位置（稍微靠右）
        player2.Position = new Vector2(100 , _screenHeight - _wallThickness - 70) ;
        player2.Velocity = Vector2.Zero ;
        
        // 重置箱子位置
        boxPosition = new Vector2(550 , _screenHeight - _wallThickness - 300) ;
        boxVelocity = Vector2.Zero ;
        
        // 重置磁悬浮平台位置
        hoverLeftPlatformPosition = hoverLeftPlatformStart ;
        hoverRightPlatformPosition = hoverRightPlatformStart ;
        
        Reset() ;  // 调用普通重置方法
    }
    
    // === 公开属性（供外部访问）===
    public bool IsLaserHitTarget => _isLaserHitTarget ;  // 激光是否击中目标（用于控制门）
    public bool IsLaserOn => _isLaserOn ;                // 激光是否开启
    public bool IsMirrorSwitchActive => _isMirrorSwitchActive ;  // 镜子开关是否激活
    public Vector2 SpikePosition => _spikePosition ;             // 陷阱位置（用于绘制）
    public Vector2 MirrorPosition => _mirrorPosition ;           // 镜子位置（用于绘制）
    public float MirrorRotation => _mirrorRotation ;             // 镜子旋转角度（用于绘制）
    public Vector2 MovingPlatformPosition => _movingPlatformPosition ;  // 移动平台位置（用于绘制）
    public bool IsMovingPlatformMovingRight => _movingPlatformMovingRight ;  // 移动平台移动方向
    public Vector2 LaserEndPosition => _laserEndPosition ;      // 激光终点位置（用于绘制）
    public Vector2 LaserStartPosition => _laserStartPosition ;  // 激光起点位置（用于绘制）
    
    // === 添加平台用于激光检测 ===
    public void AddPlatformForLaserCheck(Rectangle platformRect)
    {
        _allPlatforms.Add(platformRect) ;  // 添加平台到检测列表
    }
    
    // === 重置方法（仅重置状态，不重置位置）===
    public void Reset()
    {
        _isLaserHitTarget = false ;  // 重置激光命中状态
        _isLaserOn = false ;         // 重置激光开启状态
        _isMirrorSwitchActive = false ;  // 重置镜子开关激活状态
        _mirrorRotation = 0.8f ;     // 重置镜子旋转角度
        _portalCooldown = 0f ;       // 重置传送冷却时间
        _movingPlatformPosition = _movingPlatformStart ;  // 重置移动平台位置
        _movingPlatformMovingRight = true ;  // 重置移动平台移动方向
    }
}