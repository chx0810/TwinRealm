using Microsoft.Xna.Framework ;           // XNA核心框架，提供Vector2、Rectangle等
using Microsoft.Xna.Framework.Graphics ; // 图形相关，提供Texture2D
using Microsoft.Xna.Framework.Input ;    // 输入相关，提供KeyboardState
using System.Collections.Generic ;       // 集合相关，提供List
using System ;                           // 系统基础命名空间
using 双生秘境.Components ;               // 组件命名空间，包含PhysicsHelper
using 双生秘境.Managers ;                 // 管理器命名空间，包含SoundManager等

namespace 双生秘境 ;                       // 游戏主命名空间

public class Player                      // 玩家类，封装玩家属性和行为
{
    public Texture2D Texture ;           // 玩家纹理
    public Vector2 Position ;            // 玩家位置
    public Vector2 Velocity ;            // 玩家速度
    public bool IsOnGround ;             // 是否在地面上
    public Color PlayerColor ;           // 玩家颜色
    public Keys LeftKey ;                // 向左移动键
    public Keys RightKey ;               // 向右移动键
    public Keys JumpKey ;                // 跳跃键
    public bool IsFireCharacter ;        // 是否为火属性角色

    public Player(Texture2D texture , Vector2 startPosition , Color color , Keys left , Keys right , Keys jump)
    {
        Texture = texture ;              // 设置纹理
        Position = startPosition ;       // 设置起始位置
        Velocity = Vector2.Zero ;        // 初始化速度为零
        IsOnGround = false ;             // 初始不在地面
        PlayerColor = color ;            // 设置玩家颜色
        LeftKey = left ;                 // 设置左键
        RightKey = right ;               // 设置右键
        JumpKey = jump ;                 // 设置跳跃键
        IsFireCharacter = true ;         // 默认火属性
    }

    public void Update(KeyboardState keyboardState , float gravity , float jumpForce , float currentSpeed , SoundManager soundManager = null)
    {
        float moveInput = 0f ;           // 移动输入值

        if(keyboardState.IsKeyDown(RightKey))   // 按下右键
            moveInput += 1f ;                   // 向右移动
        if(keyboardState.IsKeyDown(LeftKey))    // 按下左键
            moveInput -= 1f ;                   // 向左移动

        Velocity.X = moveInput * currentSpeed ; // 计算水平速度

        if(keyboardState.IsKeyDown(JumpKey) && IsOnGround)  // 可跳跃且在地面
        {
            Velocity.Y = jumpForce ;            // 设置跳跃速度
            IsOnGround = false ;                // 离开地面
            if(soundManager != null)            // 音效管理器存在
                soundManager.PlayJump() ;       // 播放跳跃音效
        }

        if(!IsOnGround)                         // 不在空中
        {
            Velocity.Y += gravity ;             // 应用重力
        }

        Position += Velocity ;                  // 更新位置
    }

    public Rectangle GetBounds()                // 获取碰撞矩形
    {
        return new Rectangle((int)Position.X , (int)Position.Y , Texture.Width , Texture.Height) ;
    }
}

public class Game1 : Game                      // 游戏主类，继承Game
{
    private GraphicsDeviceManager _graphics ;   // 图形设备管理器
    private SpriteBatch _spriteBatch ;          // 精灵批处理器

    private int _screenWidth ;                  // 屏幕宽度
    private int _screenHeight ;                 // 屏幕高度

    private Player _player1 ;                   // 玩家1实例
    private Player _player2 ;                   // 玩家2实例
    private float _gravity = 0.5f ;             // 重力值
    private float _jumpForce = -14f ;           // 跳跃力
    private float _normalSpeed = 5f ;           // 正常速度
    private float _currentSpeedP1 ;             // 玩家1当前速度
    private float _currentSpeedP2 ;             // 玩家2当前速度
    private SoundManager _soundManager ;        // 音效管理器
    private EffectManager _effectManager ;      // 特效管理器
    private bool _wasLaserHitLastFrame = false ; // 上一帧激光是否命中

    private InteractionsManager _interactionsManager ;  // 交互管理器
    private PuzzleManager _puzzleManager ;              // 谜题管理器

    private Texture2D _pressurePlateTexture ;   // 压力板纹理
    private Vector2 _pressurePlatePosition ;    // 压力板位置
    private int _collectedCountLastFrame = 0 ;  // 上一帧收集数
    private int _lastCollectibleCount = 0 ;     // 上次收集物数量
    
    private Texture2D _doorTexture ;            // 门纹理
    private Vector2 _doorPosition ;             // 门位置
    
    private Texture2D _door2Texture ;           // 第二道门纹理
    private Vector2 _door2Position ;            // 第二道门位置
    
    private Texture2D _leverTexture ;           // 杠杆纹理
    private Vector2 _leverPosition ;            // 杠杆位置
    private bool _wasPressureDoorOpenLastFrame = false ;  // 上一帧压力门状态
    private bool _wasLaserDoorOpenLastFrame = false ;     // 上一帧激光门状态

    private Texture2D _hoverPlatformTexture ;   // 磁悬浮平台纹理
    private Vector2 _hoverLeftPlatformPosition ;  // 左侧平台位置
    private Vector2 _hoverRightPlatformPosition ; // 右侧平台位置
    private Vector2 _hoverLeftPlatformStart ;   // 左侧平台起始位置
    private Vector2 _hoverRightPlatformStart ;  // 右侧平台起始位置
    private float _hoverPlatformSpeed = 2f ;    // 平台移动速度

    private Texture2D _platformTexture ;        // 平台纹理
    private Texture2D _iceSwampTexture ;        // 冰沼泽纹理
    private Texture2D _fireSwampTexture ;       // 火沼泽纹理
    private Vector2 _platformPosition ;         // 平台位置
    private Vector2 _iceSwampPosition ;         // 冰沼泽位置
    private Vector2 _fireSwampPosition ;        // 火沼泽位置

    private Texture2D _winZoneTexture ;         // 胜利区域纹理
    private Vector2 _winZonePosition ;          // 胜利区域位置
    private bool _wasGameWonLastFrame = false ; // 上一帧胜利状态

    private Texture2D _wallTexture ;            // 墙壁纹理
    private int _wallThickness = 4 ;            // 墙壁厚度

    private Texture2D _iceSurfaceTexture ;      // 冰面纹理
    private Vector2 _iceSurfacePosition ;       // 冰面位置
    private Rectangle _iceSurfaceRect ;         // 冰面矩形
    private Rectangle _iceSurfaceExpandedRect ; // 冰面扩展矩形（碰撞检测）
    
    private Texture2D _boxTexture ;             // 箱子纹理
    private Vector2 _boxPosition ;              // 箱子位置
    private Vector2 _boxVelocity ;              // 箱子速度
    private bool _isBoxOnGround = false ;       // 箱子是否在地面
    
    private Texture2D _movingPlatformTexture ;  // 移动平台纹理
    private Vector2 _movingPlatformPosition ;   // 移动平台位置
    private Vector2 _movingPlatformStart ;      // 移动平台起点
    private Vector2 _movingPlatformEnd ;        // 移动平台终点
    
    private Texture2D _collectibleTexture ;     // 收集物纹理
    private List<Vector2> _collectiblePositions ;  // 收集物位置列表
    
    private Texture2D _spikeTexture ;           // 尖刺纹理
    private Vector2 _spikePosition ;            // 尖刺位置

    private Texture2D _level1PlatformTexture ;  // 第一层平台纹理
    private Texture2D _level2PlatformTexture ;  // 第二层平台纹理
    private Texture2D _level3PlatformTexture ;  // 第三层平台纹理
    private Texture2D _level4PlatformTexture ;  // 第四层平台纹理
    private Texture2D _level5PlatformTexture ;  // 第五层平台纹理
    private Vector2 _level1PlatformPosition ;   // 第一层平台位置
    private Vector2 _level2PlatformPosition ;   // 第二层平台位置
    private Vector2 _level3PlatformPosition ;   // 第三层平台位置
    private Vector2 _level4PlatformPosition ;   // 第四层平台位置
    private Vector2 _level5PlatformPosition ;   // 第五层平台位置
    
    private Texture2D _mirrorTexture ;          // 镜子纹理
    private Texture2D _laserTexture ;           // 激光纹理
    private Texture2D _mirrorSwitchTexture ;    // 镜子开关纹理
    private Texture2D _laserSwitchTexture ;     // 激光开关纹理
    private Vector2 _mirrorSwitchPosition ;     // 镜子开关位置
    private Vector2 _mirrorPosition ;           // 镜子位置
    private Vector2 _laserStartPosition ;       // 激光起点位置
    private Vector2 _laserEndPosition ;         // 激光终点位置
    private Vector2 _laserTargetPosition ;      // 激光目标位置
    private float _mirrorRotation ;             // 镜子旋转角度
    
    private Texture2D _bluePortalTexture ;      // 蓝色传送门纹理
    private Texture2D _orangePortalTexture ;    // 橙色传送门纹理
    
    private Vector2 _bluePortal1Position ;      // 蓝色传送门1位置
    private Vector2 _bluePortal2Position ;      // 蓝色传送门2位置
    private Vector2 _orangePortal1Position ;    // 橙色传送门1位置
    private Vector2 _orangePortal2Position ;    // 橙色传送门2位置

    private Texture2D _steamPlatformTexture ;   // 蒸汽平台纹理
    private Vector2 _steamPlatformPosition ;    // 蒸汽平台位置
    private float _steamPower = 0f ;            // 蒸汽功率
    private bool _isSteamActive = false ;       // 蒸汽是否激活
    private Random _random = new Random() ;     // 随机数生成器

    public Game1()                              // 构造函数
    {
        _graphics = new GraphicsDeviceManager(this) ;  // 初始化图形设备
        Content.RootDirectory = "Content" ;            // 设置内容根目录
        IsMouseVisible = true ;                        // 鼠标可见
    }

    protected override void Initialize()         // 初始化方法
    {
        _graphics.PreferredBackBufferWidth = 1600 ;  // 设置窗口宽度
        _graphics.PreferredBackBufferHeight = 900 ;  // 设置窗口高度
        _graphics.ApplyChanges() ;                   // 应用更改

        base.Initialize() ;                          // 调用基类初始化
    }

    protected override void LoadContent()        // 加载内容方法
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice) ;  // 创建精灵批处理器
        _screenWidth = GraphicsDevice.Viewport.Width ;    // 获取屏幕宽度
        _screenHeight = GraphicsDevice.Viewport.Height ;  // 获取屏幕高度

        _soundManager = new SoundManager() ;              // 创建音效管理器
        _effectManager = new EffectManager(GraphicsDevice) ;  // 创建特效管理器

        Texture2D player1Texture = CreateStickManTexture(Color.Red) ;    // 创建玩家1纹理
        Texture2D player2Texture = CreateStickManTexture(Color.Blue) ;   // 创建玩家2纹理

        _player1 = new Player(player1Texture , new Vector2(50 , _screenHeight - _wallThickness - 70) , 
                             Color.Red , Keys.Left , Keys.Right , Keys.Up) 
        { IsFireCharacter = true } ;                    // 创建玩家1实例
        
        _player2 = new Player(player2Texture , new Vector2(100 , _screenHeight - _wallThickness - 70) , 
                             Color.Blue , Keys.A , Keys.D , Keys.W) 
        { IsFireCharacter = false } ;                   // 创建玩家2实例

        _currentSpeedP1 = _normalSpeed ;                // 初始化玩家1速度
        _currentSpeedP2 = _normalSpeed ;                // 初始化玩家2速度

        _pressurePlateTexture = new Texture2D(GraphicsDevice , 100 , 20) ;  // 创建压力板纹理
        Color[] plateColor = new Color[100 * 20] ;                          // 颜色数组
        for(int i = 0 ; i < plateColor.Length ; i++) plateColor[i] = Color.Green ;  // 填充绿色
        _pressurePlateTexture.SetData(plateColor) ;                          // 设置纹理数据

        _doorTexture = new Texture2D(GraphicsDevice , 30 , 100) ;            // 创建门纹理
        Color[] doorColor = new Color[30 * 100] ;                           // 颜色数组
        for(int i = 0 ; i < doorColor.Length ; i++) doorColor[i] = Color.Blue ;  // 填充蓝色
        _doorTexture.SetData(doorColor) ;                                    // 设置纹理数据

        _door2Texture = new Texture2D(GraphicsDevice , 30 , 100) ;           // 创建第二道门纹理
        Color[] door2Color = new Color[30 * 100] ;                          // 颜色数组
        for(int i = 0 ; i < door2Color.Length ; i++) door2Color[i] = new Color(180 , 0 , 180 , 255) ;  // 填充紫色
        _door2Texture.SetData(door2Color) ;                                  // 设置纹理数据

        _winZoneTexture = new Texture2D(GraphicsDevice , 60 , 60) ;          // 创建胜利区域纹理
        Color[] winColor = new Color[60 * 60] ;                             // 颜色数组
        for(int i = 0 ; i < winColor.Length ; i++) winColor[i] = Color.Pink ;  // 填充粉色
        _winZoneTexture.SetData(winColor) ;                                  // 设置纹理数据

        _leverTexture = new Texture2D(GraphicsDevice , 20 , 60) ;            // 创建杠杆纹理
        Color[] leverColor = new Color[20 * 60] ;                           // 颜色数组
        for(int i = 0 ; i < leverColor.Length ; i++) leverColor[i] = Color.Red ;  // 填充红色
        _leverTexture.SetData(leverColor) ;                                  // 设置纹理数据

        _iceSwampTexture = new Texture2D(GraphicsDevice , 100 , 10) ;        // 创建冰沼泽纹理
        Color[] iceColor = new Color[100 * 10] ;                            // 颜色数组
        for(int i = 0 ; i < iceColor.Length ; i++) iceColor[i] = new Color(0 , 0 , 255 , 150) ;  // 填充蓝色半透明
        _iceSwampTexture.SetData(iceColor) ;                                 // 设置纹理数据

        _fireSwampTexture = new Texture2D(GraphicsDevice , 100 , 10) ;       // 创建火沼泽纹理
        Color[] fireColor = new Color[100 * 10] ;                           // 颜色数组
        for(int i = 0 ; i < fireColor.Length ; i++) fireColor[i] = new Color(255 , 0 , 0 , 150) ;  // 填充红色半透明
        _fireSwampTexture.SetData(fireColor) ;                               // 设置纹理数据

        _iceSurfaceTexture = new Texture2D(GraphicsDevice , 300 , 10) ;      // 创建冰面纹理
        Color[] iceSurfaceColors = new Color[300 * 10] ;                    // 颜色数组
        for(int i = 0 ; i < iceSurfaceColors.Length ; i++)
        {
            iceSurfaceColors[i] = new Color(150 , 200 , 255 , 150) ;        // 填充浅蓝色半透明
        }
        _iceSurfaceTexture.SetData(iceSurfaceColors) ;                       // 设置纹理数据

        _wallTexture = new Texture2D(GraphicsDevice , 1 , 1) ;               // 创建墙壁纹理
        Color[] wallColor = new Color[1] { new Color(80 , 80 , 80) } ;       // 颜色数组（灰色）
        _wallTexture.SetData(wallColor) ;                                    // 设置纹理数据

        _boxTexture = new Texture2D(GraphicsDevice , 30 , 30) ;              // 创建箱子纹理
        Color[] boxColor = new Color[30 * 30] ;                             // 颜色数组

        for(int y = 0 ; y < 30 ; y++)                                       // 遍历纹理像素
        {
            for(int x = 0 ; x < 30 ; x++)
            {
                int index = y * 30 + x ;                                    // 计算索引
                if(x == 0 || x == 29 || y == 0 || y == 29)                  // 边框
                {
                    boxColor[index] = new Color(80 , 40 , 0) ;              // 深棕色边框
                }
                else if((x / 5 + y / 5) % 2 == 0)                           // 棋盘格图案
                {
                    boxColor[index] = new Color(200 , 120 , 60) ;           // 浅木色
                }
                else
                {
                    boxColor[index] = new Color(180 , 100 , 40) ;           // 深木色
                }
            }
        }
        _boxTexture.SetData(boxColor) ;                                      // 设置箱子纹理数据
        
        _movingPlatformTexture = new Texture2D(GraphicsDevice , 100 , 20) ;  // 创建移动平台纹理
        Color[] movingPlatformColor = new Color[100 * 20] ;                 // 颜色数组
        for(int i = 0 ; i < movingPlatformColor.Length ; i++) movingPlatformColor[i] = Color.Gray ;  // 填充灰色
        _movingPlatformTexture.SetData(movingPlatformColor) ;                // 设置纹理数据
        
        _collectibleTexture = new Texture2D(GraphicsDevice , 20 , 20) ;      // 创建收集物纹理
        Color[] collectColor = new Color[20 * 20] ;                         // 颜色数组
        
        for(int y = 0 ; y < 20 ; y++)                                       // 遍历像素
        {
            for(int x = 0 ; x < 20 ; x++)
            {
                int index = y * 20 + x ;                                    // 计算索引
                int centerX = 10 ;                                          // 中心X坐标
                int centerY = 10 ;                                          // 中心Y坐标
                int distX = Math.Abs(x - centerX) ;                         // X方向距离
                int distY = Math.Abs(y - centerY) ;                         // Y方向距离
                
                if((distX + distY < 8) || (distX < 3 && distY < 8) || (distY < 3 && distX < 8))  // 星星形状条件
                {
                    collectColor[index] = Color.Gold ;                      // 金色星星
                }
                else
                {
                    collectColor[index] = Color.Transparent ;               // 透明背景
                }
            }
        }
        _collectibleTexture.SetData(collectColor) ;                          // 设置纹理数据
        
        _spikeTexture = new Texture2D(GraphicsDevice , 100 , 10) ;           // 创建尖刺纹理
        Color[] spikeColor = new Color[100 * 10] ;                          // 颜色数组
        for(int i = 0 ; i < spikeColor.Length ; i++) spikeColor[i] = Color.DarkRed ;  // 填充深红色
        _spikeTexture.SetData(spikeColor) ;                                  // 设置纹理数据

        _hoverPlatformTexture = new Texture2D(GraphicsDevice , 80 , 20) ;    // 创建磁悬浮平台纹理
        Color[] hoverColor = new Color[80 * 20] ;                           // 颜色数组
        
        for(int y = 0 ; y < 20 ; y++)                                       // 遍历像素
        {
            for(int x = 0 ; x < 80 ; x++)
            {
                int index = y * 80 + x ;                                    // 计算索引
                if(y == 0 || y == 19)                                       // 上下边框
                {
                    hoverColor[index] = Color.DarkBlue ;                    // 深蓝色边框
                }
                else if(y == 1 || y == 18)                                  // 内边框
                {
                    hoverColor[index] = Color.LightBlue ;                   // 浅蓝色内边
                }
                else if(x % 15 < 3)                                         // 垂直条纹
                {
                    hoverColor[index] = Color.Cyan ;                        // 青色条纹
                }
                else if((x / 8) % 2 == (y / 5) % 2)                         // 网格图案
                {
                    hoverColor[index] = new Color(30 , 100 , 180) ;         // 蓝色网格
                }
                else
                {
                    hoverColor[index] = new Color(20 , 80 , 160) ;          // 深蓝色背景
                }
            }
        }
        _hoverPlatformTexture.SetData(hoverColor) ;                          // 设置纹理数据

        int platformWidth = (int)(_screenWidth * 0.60f) ;                    // 计算平台宽度
        _level1PlatformTexture = new Texture2D(GraphicsDevice , platformWidth , 20) ;  // 创建第一层平台纹理
        _level2PlatformTexture = new Texture2D(GraphicsDevice , 700 , 20) ;  // 创建第二层平台纹理
        _level3PlatformTexture = new Texture2D(GraphicsDevice , platformWidth , 20) ;  // 创建第三层平台纹理
        _level4PlatformTexture = new Texture2D(GraphicsDevice , 600 , 20) ;  // 创建第四层平台纹理
        _level5PlatformTexture = new Texture2D(GraphicsDevice , 300 , 20) ;  // 创建第五层平台纹理
        Color[] level1Color = new Color[platformWidth * 20] ;               // 第一层颜色数组
        Color[] level2Color = new Color[700 * 20] ;                         // 第二层颜色数组
        Color[] level3Color = new Color[platformWidth * 20] ;               // 第三层颜色数组
        Color[] level4Color = new Color[600 * 20] ;                         // 第四层颜色数组
        Color[] level5Color = new Color[300 * 20] ;                         // 第五层颜色数组
        for(int i = 0 ; i < level1Color.Length ; i++) 
        {
            level1Color[i] = new Color(100 , 100 , 100) ;                   // 灰色第一层
            level3Color[i] = new Color(80 , 100 , 120) ;                    // 蓝灰色第三层
        }
        for(int i = 0 ; i < level2Color.Length ; i++)
        {
            level2Color[i] = new Color(120 , 80 , 40) ;                     // 棕色第二层
        }
        for(int i = 0 ; i < level4Color.Length ; i++)
        {
            level4Color[i] = new Color(100 , 120 , 80) ;                    // 黄绿色第四层
        }
        for(int i = 0 ; i < level5Color.Length ; i++)
        {
            level5Color[i] = new Color(140 , 80 , 120) ;                    // 紫红色第五层
        }
        _level1PlatformTexture.SetData(level1Color) ;                        // 设置第一层纹理数据
        _level2PlatformTexture.SetData(level2Color) ;                        // 设置第二层纹理数据
        _level3PlatformTexture.SetData(level3Color) ;                        // 设置第三层纹理数据
        _level4PlatformTexture.SetData(level4Color) ;                        // 设置第四层纹理数据
        _level5PlatformTexture.SetData(level5Color) ;                        // 设置第五层纹理数据

        _mirrorTexture = new Texture2D(GraphicsDevice , 60 , 10) ;           // 创建镜子纹理
        Color[] mirrorColor = new Color[60 * 10] ;                          // 颜色数组
        for(int i = 0 ; i < mirrorColor.Length ; i++) mirrorColor[i] = Color.Silver ;  // 填充银色
        _mirrorTexture.SetData(mirrorColor) ;                                // 设置纹理数据
        
        _laserTexture = new Texture2D(GraphicsDevice , 1 , 1) ;              // 创建激光纹理
        Color[] laserColor = new Color[1] { Color.Red } ;                   // 颜色数组（红色）
        _laserTexture.SetData(laserColor) ;                                  // 设置纹理数据
        
        _bluePortalTexture = new Texture2D(GraphicsDevice , 10 , 50) ;       // 创建蓝色传送门纹理
        Color[] bluePortalColor = new Color[10 * 50] ;                      // 颜色数组
        for(int i = 0 ; i < bluePortalColor.Length ; i++) bluePortalColor[i] = new Color(0 , 100 , 255 , 200) ;  // 填充蓝色半透明
        _bluePortalTexture.SetData(bluePortalColor) ;                        // 设置纹理数据
        
        _orangePortalTexture = new Texture2D(GraphicsDevice , 10 , 50) ;     // 创建橙色传送门纹理
        Color[] orangePortalColor = new Color[10 * 50] ;                    // 颜色数组
        for(int i = 0 ; i < orangePortalColor.Length ; i++) orangePortalColor[i] = new Color(255 , 150 , 0 , 200) ;  // 填充橙色半透明
        _orangePortalTexture.SetData(orangePortalColor) ;                    // 设置纹理数据

        _mirrorSwitchTexture = new Texture2D(GraphicsDevice , 30 , 30) ;     // 创建镜子开关纹理
        Color[] switchColor = new Color[30 * 30] ;                          // 颜色数组
        for(int i = 0 ; i < switchColor.Length ; i++)
        {
            int x = i % 30 ;                                                // 像素X坐标
            int y = i / 30 ;                                                // 像素Y坐标
            int centerX = 15 ;                                              // 中心X坐标
            int centerY = 15 ;                                              // 中心Y坐标
            float distance = Vector2.Distance(new Vector2(x , y) , new Vector2(centerX , centerY)) ;  // 计算到中心距离
            if(distance <= 12)                                              // 圆形区域
            {
                switchColor[i] = Color.LightBlue ;                          // 浅蓝色开关
            }
            else
            {
                switchColor[i] = Color.Transparent ;                        // 透明背景
            }
        }
        _mirrorSwitchTexture.SetData(switchColor) ;                          // 设置纹理数据

        _laserSwitchTexture = new Texture2D(GraphicsDevice , 40 , 40) ;      // 创建激光开关纹理
        Color[] laserSwitchColors = new Color[40 * 40] ;                    // 颜色数组
        for(int i = 0 ; i < laserSwitchColors.Length ; i++)
        {
            int x = i % 40 ;                                                // 像素X坐标
            int y = i / 40 ;                                                // 像素Y坐标
            if(x == 0 || x == 39 || y == 0 || y == 39)                      // 边框
            {
                laserSwitchColors[i] = Color.DarkGreen ;                    // 深绿色边框
            }
            else
            {
                laserSwitchColors[i] = Color.LimeGreen ;                    // 亮绿色内部
            }
        }
        _laserSwitchTexture.SetData(laserSwitchColors) ;                     // 设置纹理数据

        _steamPlatformTexture = new Texture2D(GraphicsDevice , 80 , 20) ;    // 创建蒸汽平台纹理
        Color[] steamPlatformColors = new Color[80 * 20] ;                  // 颜色数组
        for(int i = 0 ; i < steamPlatformColors.Length ; i++)
        {
            int x = i % 80 ;                                                // 像素X坐标
            int y = i / 80 ;                                                // 像素Y坐标
            if(y == 0 || y == 19)                                           // 上下边框
                steamPlatformColors[i] = Color.DarkGray ;                   // 深灰色边框
            else if(x % 10 < 3)                                             // 蒸汽喷口条纹
                steamPlatformColors[i] = Color.LightBlue ;                  // 浅蓝色条纹
            else
                steamPlatformColors[i] = new Color(100 , 100 , 120) ;       // 灰色背景
        }
        _steamPlatformTexture.SetData(steamPlatformColors) ;                 // 设置纹理数据

        _level1PlatformPosition = new Vector2(0 , _screenHeight - _wallThickness - 20) ;  // 第一层平台位置
        _iceSwampPosition = new Vector2(700 , _screenHeight - _wallThickness - 20) ;      // 冰沼泽位置
        _fireSwampPosition = new Vector2(300 , _screenHeight - _wallThickness - 200) ;    // 火沼泽位置
        _iceSurfacePosition = new Vector2(330 , _screenHeight - _wallThickness - 20) ;    // 冰面位置
        _mirrorSwitchPosition = new Vector2(200 , _screenHeight - _wallThickness - 50) ;  // 镜子开关位置
        _spikePosition = new Vector2(120 , _screenHeight - _wallThickness - 400) ;        // 尖刺位置
        _steamPlatformPosition = new Vector2(1480 , _screenHeight - _wallThickness - 50) ;  // 蒸汽平台位置

        _level2PlatformPosition = new Vector2(270 , _screenHeight - _wallThickness - 200) ;  // 第二层平台位置
        _boxPosition = new Vector2(500 , _screenHeight - _wallThickness - 300) ;           // 箱子初始位置
        //_seesawBasePosition = new Vector2(1300 , _screenHeight - _wallThickness - 25) ;   // 跷跷板基座位置（注释掉）
        //_seesawPlankPosition = new Vector2(1190 , _screenHeight - _wallThickness - 33) ;  // 跷跷板木板位置（注释掉）

        _level3PlatformPosition = new Vector2(0 , _screenHeight - _wallThickness - 400) ;  // 第三层平台位置
        _hoverLeftPlatformStart = new Vector2(980 , 600) ;                                // 左侧平台起始位置
        _hoverRightPlatformStart = new Vector2(1180 , 600) ;                              // 右侧平台起始位置
        _hoverLeftPlatformPosition = _hoverLeftPlatformStart ;                            // 初始化左侧平台位置
        _hoverRightPlatformPosition = _hoverRightPlatformStart ;                          // 初始化右侧平台位置

        _level4PlatformPosition = new Vector2(200 , _screenHeight - _wallThickness - 690) ;  // 第四层平台位置
        _pressurePlatePosition = new Vector2(500 , _screenHeight - _wallThickness - 400) ;   // 压力板位置
        _doorPosition = new Vector2(1350 , 0) ;                                            // 第一道门位置
        
        _mirrorPosition = new Vector2(400 , _screenHeight - _wallThickness - 450) ;        // 镜子位置
        _mirrorRotation = 0.8f ;                                                          // 镜子初始旋转角度
        _laserStartPosition = new Vector2(300 , _screenHeight - _wallThickness - 400) ;    // 激光起点位置
        _laserTargetPosition = new Vector2(_screenWidth / 2 - 50 , 250) ;                  // 激光目标位置
        _door2Position = new Vector2(1400 , 0) ;                                          // 第二道门位置

        _level5PlatformPosition = new Vector2(1300 , 100) ;                               // 第五层平台位置
        _winZonePosition = new Vector2(1470 , 30) ;                                       // 胜利区域位置

        _movingPlatformStart = new Vector2(800 , _screenHeight - _wallThickness - 690) ;  // 移动平台起点
        _movingPlatformEnd = new Vector2(1130 , _screenHeight - _wallThickness - 690) ;   // 移动平台终点
        _movingPlatformPosition = _movingPlatformStart ;                                  // 初始化移动平台位置

        _leverPosition = new Vector2(50 , _screenHeight - _wallThickness - 460) ;         // 杠杆位置

        _bluePortal1Position = new Vector2(700 , _screenHeight - _wallThickness - 250) ;  // 蓝色传送门1位置
        _bluePortal2Position = new Vector2(900 , _screenHeight - _wallThickness - 250) ;  // 蓝色传送门2位置
        _orangePortal1Position = new Vector2(1540 , _screenHeight - _wallThickness - 50) ;  // 橙色传送门1位置
        _orangePortal2Position = new Vector2(200 , _screenHeight - _wallThickness - 740) ;  // 橙色传送门2位置

        _collectiblePositions = new List<Vector2>()                                       // 收集物位置列表
        {
            new Vector2(750 , _screenHeight - _wallThickness - 80) ,                     // 第一个收集物
            new Vector2(700 , _screenHeight - _wallThickness - 650) ,                    // 第二个收集物
            new Vector2(1530 , _screenHeight - _wallThickness - 650)                     // 第三个收集物
        } ;

        _iceSurfaceRect = new Rectangle((int)_iceSurfacePosition.X , (int)_iceSurfacePosition.Y , 
                               _iceSurfaceTexture.Width , _iceSurfaceTexture.Height) ;    // 冰面碰撞矩形
                               
        _iceSurfaceExpandedRect = new Rectangle(                                          // 扩展冰面碰撞矩形
            (int)_iceSurfacePosition.X - 10 ,
            (int)_iceSurfacePosition.Y - 5 ,
            _iceSurfaceTexture.Width + 20 ,
            _iceSurfaceTexture.Height + 10
        ) ;

        _interactionsManager = new InteractionsManager(                                   // 创建交互管理器
            _pressurePlatePosition ,                                                      // 压力板位置
            _doorPosition ,                                                               // 门位置
            _door2Position ,                                                              // 第二道门位置
            _leverPosition ,                                                              // 杠杆位置
            _winZonePosition ,                                                            // 胜利区域位置
            _collectiblePositions                                                         // 收集物位置列表
        ) ;

        List<Rectangle> allPlatformsForLaser = new List<Rectangle>()                     // 激光检测平台列表
        {
            new Rectangle((int)_level3PlatformPosition.X , (int)_level3PlatformPosition.Y , 
                        (int)(_screenWidth * 0.60f) , 20) ,                              // 第三层平台
            new Rectangle((int)_level4PlatformPosition.X , (int)_level4PlatformPosition.Y , 
                        600 , 20)                                                        // 第四层平台
        };

        _puzzleManager = new PuzzleManager(                                              // 创建谜题管理器
            _screenWidth ,                                                               // 屏幕宽度
            _screenHeight ,                                                              // 屏幕高度
            _wallThickness ,                                                             // 墙壁厚度
            _mirrorPosition ,                                                            // 镜子位置
            _mirrorSwitchPosition ,                                                      // 镜子开关位置
            _laserStartPosition ,                                                        // 激光起点位置
            _laserTargetPosition ,                                                       // 激光目标位置
            _bluePortal1Position ,                                                       // 蓝色传送门1位置
            _bluePortal2Position ,                                                       // 蓝色传送门2位置
            _orangePortal1Position ,                                                     // 橙色传送门1位置
            _orangePortal2Position ,                                                     // 橙色传送门2位置
            _movingPlatformStart ,                                                       // 移动平台起点
            _movingPlatformEnd ,                                                         // 移动平台终点
            _spikePosition ,                                                             // 尖刺位置
            allPlatformsForLaser                                                        // 平台列表
        );
    }

    private Texture2D CreateStickManTexture(Color color)      // 创建火柴人纹理
    {
        Texture2D texture = new Texture2D(GraphicsDevice , 20 , 40) ;  // 创建纹理
        Color[] playerColor = new Color[20 * 40] ;                     // 颜色数组

        for(int y = 0 ; y < 40 ; y++)                                 // 遍历像素
        {
            for(int x = 0 ; x < 20 ; x++)
            {
                int index = y * 20 + x ;                              // 计算索引
                if(x >= 8 && x <= 12 && y >= 5 && y <= 9)             // 头部区域
                {
                    int distX = x - 10 ;                              // 到中心X距离
                    int distY = y - 7 ;                               // 到中心Y距离
                    if(distX * distX + distY * distY <= 9)            // 圆形头部
                        playerColor[index] = color ;                  // 设置颜色
                }
                else if(x == 10 && y >= 10 && y <= 25)                // 身体
                {
                    playerColor[index] = color ;                      // 设置颜色
                }
                else if(y >= 12 && y <= 18 && x == 10 - (y - 12))     // 左臂
                {
                    playerColor[index] = color ;                      // 设置颜色
                }
                else if(y >= 12 && y <= 18 && x == 10 + (y - 12))     // 右臂
                {
                    playerColor[index] = color ;                      // 设置颜色
                }
                else if(y >= 25 && y <= 35 && x == 10 - (y - 25))     // 左腿
                {
                    playerColor[index] = color ;                      // 设置颜色
                }
                else if(y >= 25 && y <= 35 && x == 10 + (y - 25))     // 右腿
                {
                    playerColor[index] = color ;                      // 设置颜色
                }
                else
                {
                    playerColor[index] = Color.Transparent ;          // 透明背景
                }
            }
        }
        texture.SetData(playerColor) ;                                 // 设置纹理数据
        return texture ;                                               // 返回纹理
    }

    protected override void Update(GameTime gameTime)                // 更新游戏逻辑
    {
        if(GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit() ;                                                 // 按ESC退出游戏

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds ;  // 获取时间增量
        KeyboardState keyboardState = Keyboard.GetState() ;               // 获取键盘状态

        _effectManager.Update(deltaTime) ;                                // 更新特效

        bool player1WasOnGround = _player1.IsOnGround ;                   // 记录玩家1前一帧地面状态
        bool player2WasOnGround = _player2.IsOnGround ;                   // 记录玩家2前一帧地面状态
        Vector2 player1PrevVelocity = _player1.Velocity ;                 // 记录玩家1前一帧速度
        Vector2 player2PrevVelocity = _player2.Velocity ;                 // 记录玩家2前一帧速度

        _player1.Update(keyboardState , _gravity , _jumpForce , _currentSpeedP1 , _soundManager) ;  // 更新玩家1
        _player2.Update(keyboardState , _gravity , _jumpForce , _currentSpeedP2 , _soundManager) ;  // 更新玩家2

        if(_player1.Velocity.Length() > 0.5f)                            // 玩家1在移动
        {
            Vector2 trailPos1 = _player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height) ;  // 轨迹位置
            _effectManager.CreatePlayerTrail(trailPos1 , _player1.IsFireCharacter , _player1.Velocity) ;  // 创建玩家轨迹特效
        }
        
        if(_player2.Velocity.Length() > 0.5f)                            // 玩家2在移动
        {
            Vector2 trailPos2 = _player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height) ;  // 轨迹位置
            _effectManager.CreatePlayerTrail(trailPos2 , _player2.IsFireCharacter , _player2.Velocity) ;  // 创建玩家轨迹特效
        }
        
        if(!player1WasOnGround && _player1.IsOnGround && Math.Abs(player1PrevVelocity.Y) > 5f)  // 玩家1着陆
        {
            Vector2 landPos1 = _player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height) ;  // 着陆位置
            float impactForce = Math.Abs(player1PrevVelocity.Y) ;                            // 冲击力
            _effectManager.CreateLandingDust(landPos1 , impactForce) ;                       // 创建着陆灰尘特效
        }
        
        if(!player2WasOnGround && _player2.IsOnGround && Math.Abs(player2PrevVelocity.Y) > 5f)  // 玩家2着陆
        {
            Vector2 landPos2 = _player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height) ;  // 着陆位置
            float impactForce = Math.Abs(player2PrevVelocity.Y) ;                            // 冲击力
            _effectManager.CreateLandingDust(landPos2 , impactForce) ;                       // 创建着陆灰尘特效
        }

        Rectangle iceSwampRect = new Rectangle((int)_iceSwampPosition.X , (int)_iceSwampPosition.Y , _iceSwampTexture.Width , _iceSwampTexture.Height) ;  // 冰沼泽矩形
        Rectangle fireSwampRect = new Rectangle((int)_fireSwampPosition.X , (int)_fireSwampPosition.Y , _fireSwampTexture.Width , _fireSwampTexture.Height) ;  // 火沼泽矩形
        
        Rectangle player1Rect = _player1.GetBounds() ;                   // 玩家1碰撞矩形
        Rectangle player2Rect = _player2.GetBounds() ;                   // 玩家2碰撞矩形
        
        if((player1Rect.Intersects(iceSwampRect) && !_player1.IsFireCharacter) ||
            (player2Rect.Intersects(iceSwampRect) && !_player2.IsFireCharacter))  // 玩家进入属性不对的沼泽
        {
            Vector2 steamPos = new Vector2(_iceSwampPosition.X + _iceSwampTexture.Width / 2 , _iceSwampPosition.Y - 10) ;  // 蒸汽位置
            _effectManager.CreateSwampSteam(steamPos , false) ;                 // 创建沼泽蒸汽特效
        }
        
        if((player1Rect.Intersects(fireSwampRect) && _player1.IsFireCharacter) ||
            (player2Rect.Intersects(fireSwampRect) && _player2.IsFireCharacter))  // 玩家进入属性不对的沼泽
        {
            Vector2 steamPos = new Vector2(_fireSwampPosition.X + _fireSwampTexture.Width / 2 , _fireSwampPosition.Y - 10) ;  // 蒸汽位置
            _effectManager.CreateSwampSteam(steamPos , true) ;                  // 创建沼泽蒸汽特效
        }
        
        PuzzleElements.HandleSwampEffects(_player1 , _player2 , iceSwampRect , fireSwampRect , ResetLevel) ;  // 处理沼泽效果

        Rectangle spikeRect = new Rectangle((int)_spikePosition.X , (int)_spikePosition.Y , _spikeTexture.Width , _spikeTexture.Height) ;  // 尖刺矩形
        
        if(player1Rect.Intersects(spikeRect) || player2Rect.Intersects(spikeRect))  // 玩家碰到尖刺
        {
            if(player1Rect.Intersects(spikeRect))                                   // 玩家1碰到尖刺
            {
                _effectManager.CreateLaserHit(_player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height / 2)) ;  // 创建激光命中特效
            }
            if(player2Rect.Intersects(spikeRect))                                   // 玩家2碰到尖刺
            {
                _effectManager.CreateLaserHit(_player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height / 2)) ;  // 创建激光命中特效
            }
            
            ResetLevel() ;                                                          // 重置关卡
        }

        PuzzleElements.HandleIceSurface(_player1 , _player2 , 
            _iceSurfaceRect , _iceSurfaceExpandedRect ,
            ref _currentSpeedP1 , ref _currentSpeedP2 , _normalSpeed) ;             // 处理冰面效果
        
        if(player1Rect.Intersects(_iceSurfaceExpandedRect) && _player1.Velocity.Length() > 1f)  // 玩家1在冰面滑动
        {
            Vector2 slidePos1 = _player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height) ;  // 滑动位置
            _effectManager.CreateIceSlide(slidePos1 , _player1.Velocity) ;          // 创建冰面滑动特效
        }
        
        if(player2Rect.Intersects(_iceSurfaceExpandedRect) && _player2.Velocity.Length() > 1f)  // 玩家2在冰面滑动
        {
            Vector2 slidePos2 = _player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height) ;  // 滑动位置
            _effectManager.CreateIceSlide(slidePos2 , _player2.Velocity) ;          // 创建冰面滑动特效
        }

        if(!_isBoxOnGround)                            // 箱子不在空中
        {
            _boxVelocity.Y += _gravity ;               // 应用重力
        }
        _boxPosition += _boxVelocity ;                  // 更新箱子位置
        _isBoxOnGround = false ;                       // 重置地面状态

        Rectangle boxRect = new Rectangle((int)_boxPosition.X , (int)_boxPosition.Y , _boxTexture.Width , _boxTexture.Height) ;  // 箱子碰撞矩形

        Rectangle topWall = new Rectangle(0 , 0 , _screenWidth , _wallThickness) ;      // 顶部墙壁
        Rectangle bottomWall = new Rectangle(0 , _screenHeight - _wallThickness , _screenWidth , _wallThickness) ;  // 底部墙壁
        Rectangle leftWall = new Rectangle(0 , 0 , _wallThickness , _screenHeight) ;    // 左侧墙壁
        Rectangle rightWall = new Rectangle(_screenWidth - _wallThickness , 0 , _wallThickness , _screenHeight) ;  // 右侧墙壁

        PhysicsHelper.HandlePlayerWallCollision(_player1 , leftWall , rightWall , topWall , bottomWall) ;  // 处理玩家1墙壁碰撞
        PhysicsHelper.HandlePlayerWallCollision(_player2 , leftWall , rightWall , topWall , bottomWall) ;  // 处理玩家2墙壁碰撞

        if(boxRect.Intersects(leftWall))                 // 箱子碰到左墙
        {
            _boxPosition.X = leftWall.Right ;            // 调整箱子位置
            _boxVelocity.X = 0 ;                         // 重置水平速度
        }
        if(boxRect.Intersects(rightWall))                // 箱子碰到右墙
        {
            _boxPosition.X = rightWall.Left - _boxTexture.Width ;  // 调整箱子位置
            _boxVelocity.X = 0 ;                         // 重置水平速度
        }
        if(boxRect.Intersects(bottomWall))               // 箱子碰到下墙
        {
            _boxPosition.Y = bottomWall.Top - _boxTexture.Height ;  // 调整箱子位置
            _boxVelocity.Y = 0 ;                         // 重置垂直速度
            _isBoxOnGround = true ;                      // 标记箱子在地面
        }

        int platformWidth = (int)(_screenWidth * 0.60f) ;        // 平台宽度
        Rectangle level1Rect = new Rectangle((int)_level1PlatformPosition.X , (int)_level1PlatformPosition.Y , platformWidth , 20) ;  // 第一层平台矩形
        Rectangle level2Rect = new Rectangle((int)_level2PlatformPosition.X , (int)_level2PlatformPosition.Y , 700 , 20) ;           // 第二层平台矩形
        Rectangle level3Rect = new Rectangle((int)_level3PlatformPosition.X , (int)_level3PlatformPosition.Y , platformWidth , 20) ;  // 第三层平台矩形
        Rectangle level4Rect = new Rectangle((int)_level4PlatformPosition.X , (int)_level4PlatformPosition.Y , 600 , 20) ;           // 第四层平台矩形
        Rectangle level5Rect = new Rectangle((int)_level5PlatformPosition.X , (int)_level5PlatformPosition.Y , 300 , 20) ;           // 第五层平台矩形

        PhysicsHelper.HandlePlayerPlatformCollision(_player1 , level1Rect , level2Rect , level3Rect , level4Rect , level5Rect) ;  // 处理玩家1平台碰撞
        PhysicsHelper.HandlePlayerPlatformCollision(_player2 , level1Rect , level2Rect , level3Rect , level4Rect , level5Rect) ;  // 处理玩家2平台碰撞

        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , level1Rect) ;  // 处理箱子与第一层平台碰撞
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , level2Rect) ;  // 处理箱子与第二层平台碰撞
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , level3Rect) ;  // 处理箱子与第三层平台碰撞
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , level4Rect) ;  // 处理箱子与第四层平台碰撞

        Rectangle iceSurfacePlatformRect = new Rectangle((int)_iceSurfacePosition.X , (int)_iceSurfacePosition.Y , _iceSurfaceTexture.Width , _iceSurfaceTexture.Height) ;  // 冰面平台矩形

        PhysicsHelper.HandlePlayerPlatformCollision(_player1 , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect) ;  // 处理玩家1与冰面碰撞
        PhysicsHelper.HandlePlayerPlatformCollision(_player2 , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect , iceSurfacePlatformRect) ;  // 处理玩家2与冰面碰撞

        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , iceSurfacePlatformRect) ;  // 处理箱子与冰面碰撞

        Rectangle leftPlatformRect = new Rectangle((int)_hoverLeftPlatformPosition.X , (int)_hoverLeftPlatformPosition.Y , _hoverPlatformTexture.Width , _hoverPlatformTexture.Height) ;  // 左侧平台矩形
        Rectangle rightPlatformRect = new Rectangle((int)_hoverRightPlatformPosition.X , (int)_hoverRightPlatformPosition.Y , _hoverPlatformTexture.Width , _hoverPlatformTexture.Height) ;  // 右侧平台矩形
        
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , leftPlatformRect) ;  // 处理箱子与左侧平台碰撞
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , rightPlatformRect) ;  // 处理箱子与右侧平台碰撞

        Rectangle movingPlatformRect = new Rectangle((int)_puzzleManager.MovingPlatformPosition.X , (int)_puzzleManager.MovingPlatformPosition.Y , _movingPlatformTexture.Width , _movingPlatformTexture.Height) ;  // 移动平台矩形
        PhysicsHelper.HandleBoxCollisionWithPlatform(ref _boxPosition , ref _boxVelocity , ref _isBoxOnGround , _boxTexture.Width , _boxTexture.Height , movingPlatformRect) ;  // 处理箱子与移动平台碰撞

        PuzzleElements.HandleHoverPlatformPhysics(_player1 , _player2 , _boxPosition , _boxTexture , 
            ref _hoverLeftPlatformPosition , ref _hoverRightPlatformPosition , 
            _hoverLeftPlatformStart , _hoverRightPlatformStart , 
            _hoverPlatformTexture , _hoverPlatformSpeed) ;  // 处理磁悬浮平台物理

        PuzzleElements.HandleHoverPlatformCollision(_player1 , _player2 , ref _boxPosition , _boxTexture , 
            ref _boxVelocity , ref _isBoxOnGround ,
            _hoverLeftPlatformPosition , _hoverRightPlatformPosition , 
            _hoverPlatformTexture) ;  // 处理磁悬浮平台碰撞
            
        PhysicsHelper.HandlePlayerOnBox(_player1 , _player2 , boxRect , _isBoxOnGround) ;  // 处理玩家站在箱子上

        _interactionsManager.Update(_player1 , _player2 , _boxPosition , 
            _boxTexture.Width , _boxTexture.Height , ref _boxVelocity ,
            keyboardState , _puzzleManager.IsLaserHitTarget) ;  // 更新交互管理器

        int previousCount = _collectedCountLastFrame ;          // 记录前一帧收集数
        _collectedCountLastFrame = _interactionsManager.CollectedCount ;  // 更新当前收集数

        if(_interactionsManager.CollectedCount > previousCount)  // 收集到新物品
        {
            _soundManager.PlayCollect() ;                       // 播放收集音效
            Vector2 collectEffectPos = Vector2.Lerp(
                _player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height / 2) ,
                _player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height / 2) ,
                0.5f) ;                                        // 计算特效位置（两玩家中间）
            _effectManager.CreateCollectReward(collectEffectPos) ;  // 创建收集奖励特效
        }

        if(_interactionsManager.LeverJustSwitched)              // 杠杆刚刚切换
        {
            _soundManager.PlaySwitch() ;                       // 播放切换音效
            Vector2 leverEffectPos = new Vector2(_leverPosition.X + 10 , _leverPosition.Y + 30) ;  // 杠杆特效位置
            _effectManager.CreatePushSpark(leverEffectPos , Vector2.UnitY) ;  // 创建推动火花特效
        }

        bool isPressureDoorOpenNow = _interactionsManager.IsDoorOpen ;  // 当前压力门状态
        if(isPressureDoorOpenNow && !_wasPressureDoorOpenLastFrame)     // 压力门刚打开
        {
            _soundManager.PlayDoorOpen() ;                             // 播放开门音效
            Vector2 doorEffectPos = new Vector2(_doorPosition.X + 15 , _doorPosition.Y + 50) ;  // 门特效位置
            _effectManager.CreateDoorOpen(doorEffectPos) ;             // 创建开门特效
        }
        _wasPressureDoorOpenLastFrame = isPressureDoorOpenNow ;        // 更新前一帧状态

        bool isLaserDoorOpenNow = _interactionsManager.IsDoor2Open ;   // 当前激光门状态
        if(isLaserDoorOpenNow && !_wasLaserDoorOpenLastFrame)          // 激光门刚打开
        {
            _soundManager.PlayDoorOpen() ;                             // 播放开门音效
            Vector2 door2EffectPos = new Vector2(_door2Position.X + 15 , _door2Position.Y + 50) ;  // 第二道门特效位置
            _effectManager.CreateDoorOpen(door2EffectPos) ;            // 创建开门特效
        }
        _wasLaserDoorOpenLastFrame = isLaserDoorOpenNow ;              // 更新前一帧状态

        _collectiblePositions = _interactionsManager.CollectiblePositions ;  // 更新收集物位置列表

        bool wasBoxPushed = PhysicsHelper.HandleBoxPushing(_player1 , _player2 , ref _boxPosition , _boxTexture ,
                            player1Rect , player2Rect , boxRect , keyboardState , _screenWidth) ;  // 处理箱子推动
        
        if(wasBoxPushed)                                              // 箱子被推动
        {
            Vector2 sparkPos = new Vector2(_boxPosition.X + _boxTexture.Width / 2 , _boxPosition.Y + _boxTexture.Height / 2) ;  // 火花位置
            Vector2 pushDirection = Vector2.Zero ;                    // 推动方向
            if(keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.D))
                pushDirection = Vector2.UnitX ;                       // 向右推动
            else if(keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A))
                pushDirection = -Vector2.UnitX ;                      // 向左推动
                
            if(pushDirection != Vector2.Zero)                         // 有推动方向
                _effectManager.CreatePushSpark(sparkPos , pushDirection) ;  // 创建推动火花特效
        }

        _interactionsManager.HandleDoorCollision(_player1 , _player2 , _boxPosition ,
            _boxTexture.Width , _boxTexture.Height , ref _boxVelocity) ;  // 处理门碰撞
        
        _puzzleManager.Update(_player1 , _player2 , gameTime , keyboardState , 
                    _interactionsManager.IsLeverOn , _soundManager , ResetLevel) ;  // 更新谜题管理器
        
        if(_puzzleManager.IsLaserHitTarget && !_wasLaserHitLastFrame)  // 激光刚命中目标
        {
            Vector2 laserHitPos = new Vector2(_laserTargetPosition.X + 30 , _laserTargetPosition.Y + 15) ;  // 激光命中位置
            _effectManager.CreateLaserHit(laserHitPos) ;               // 创建激光命中特效
        }
        _wasLaserHitLastFrame = _puzzleManager.IsLaserHitTarget ;      // 更新前一帧激光状态

        PuzzleElements.HandleSteamPlatform(_player1 , _player2 , ref _steamPlatformPosition ,
            _steamPlatformTexture , ref _steamPower , ref _isSteamActive ,
            _screenHeight , _wallThickness , _random , deltaTime) ;    // 处理蒸汽平台

        if(_isSteamActive)                                            // 蒸汽平台激活
        {
            float steamVolume = MathHelper.Clamp(_steamPower / 20f , 0.3f , 1.0f) ;  // 计算蒸汽音量
            _soundManager.PlaySteam() ;                               // 播放蒸汽音效
            Vector2 platformBottomCenter = new Vector2(
                _steamPlatformPosition.X + _steamPlatformTexture.Width / 2 ,
                _steamPlatformPosition.Y + _steamPlatformTexture.Height
            ) ;                                                       // 平台底部中心位置
            _effectManager.CreateSteamPlatformJet(platformBottomCenter , _steamPower) ;  // 创建蒸汽平台喷气特效
            
            if(_steamPower > 12f)                                     // 蒸汽功率足够大
            {
                Vector2 leftVentPos = new Vector2(
                    _steamPlatformPosition.X + 10 ,
                    _steamPlatformPosition.Y + _steamPlatformTexture.Height
                ) ;                                                   // 左侧通风口位置
                _effectManager.CreateSwampSteam(leftVentPos , true) ;  // 创建左侧蒸汽特效
                Vector2 rightVentPos = new Vector2(
                    _steamPlatformPosition.X + _steamPlatformTexture.Width - 10 ,
                    _steamPlatformPosition.Y + _steamPlatformTexture.Height
                ) ;                                                   // 右侧通风口位置
                _effectManager.CreateSwampSteam(rightVentPos , true) ;  // 创建右侧蒸汽特效
            }
        }

        if(_interactionsManager.IsGameWon && !_wasGameWonLastFrame)   // 游戏刚胜利
        {
            _soundManager.PlayWin() ;                                 // 播放胜利音效
            Vector2 winCenter = new Vector2(_screenWidth / 2 , _screenHeight / 2) ;  // 屏幕中心
            _effectManager.CreateVictoryFirework(winCenter) ;         // 创建胜利烟花特效
            _effectManager.CreateVictoryFirework(_player1.Position + new Vector2(_player1.Texture.Width / 2 , _player1.Texture.Height / 2)) ;  // 玩家1位置烟花
            _effectManager.CreateVictoryFirework(_player2.Position + new Vector2(_player2.Texture.Width / 2 , _player2.Texture.Height / 2)) ;  // 玩家2位置烟花
        }
        _wasGameWonLastFrame = _interactionsManager.IsGameWon ;       // 更新前一帧胜利状态

        base.Update(gameTime) ;                                       // 调用基类更新
    }

    private void ResetLevel()                                         // 重置关卡
    {
        _soundManager.PlayReset() ;                                   // 播放重置音效
        _effectManager.Clear() ;                                      // 清除所有特效
        _lastCollectibleCount = _interactionsManager.CollectedCount ;  // 记录收集数
        _player1.Position = new Vector2(50 , _screenHeight - _wallThickness - 70) ;  // 重置玩家1位置
        _player1.Velocity = Vector2.Zero ;                            // 重置玩家1速度
        _player2.Position = new Vector2(100 , _screenHeight - _wallThickness - 70) ;  // 重置玩家2位置
        _player2.Velocity = Vector2.Zero ;                            // 重置玩家2速度
        _boxPosition = new Vector2(550 , _screenHeight - _wallThickness - 300) ;  // 重置箱子位置
        _boxVelocity = Vector2.Zero ;                                 // 重置箱子速度
        _hoverLeftPlatformPosition = _hoverLeftPlatformStart ;        // 重置左侧平台位置
        _hoverRightPlatformPosition = _hoverRightPlatformStart ;      // 重置右侧平台位置
        _collectiblePositions = new List<Vector2>()                   // 重置收集物位置
        {
            new Vector2(750 , _screenHeight - _wallThickness - 80) ,  // 第一个收集物
            new Vector2(700 , _screenHeight - _wallThickness - 650) , // 第二个收集物
            new Vector2(1530 , _screenHeight - _wallThickness - 650)  // 第三个收集物
        } ;
        _interactionsManager.Reset() ;                                // 重置交互管理器
        _puzzleManager.Reset() ;                                      // 重置谜题管理器
        _interactionsManager.CollectiblePositions.Clear() ;           // 清空收集物列表
        _interactionsManager.CollectiblePositions.AddRange(_collectiblePositions) ;  // 重新添加收集物
    }

    protected override void Draw(GameTime gameTime)                   // 绘制游戏
    {
        GraphicsDevice.Clear(Color.Black) ;            // 黑色背景

        _spriteBatch.Begin(SpriteSortMode.Deferred , BlendState.Additive) ;  // 开始绘制特效（加法混合）
        _effectManager.Draw(_spriteBatch) ;                          // 绘制特效
        _spriteBatch.End() ;                                         // 结束绘制特效

        _spriteBatch.Begin() ;                                       // 开始绘制游戏对象

        _spriteBatch.Draw(_wallTexture , new Rectangle(0 , 0 , _screenWidth , _wallThickness) , Color.White) ;  // 绘制顶部墙壁
        _spriteBatch.Draw(_wallTexture , new Rectangle(0 , _screenHeight - _wallThickness , _screenWidth , _wallThickness) , Color.White) ;  // 绘制底部墙壁
        _spriteBatch.Draw(_wallTexture , new Rectangle(0 , 0 , _wallThickness , _screenHeight) , Color.White) ;  // 绘制左侧墙壁
        _spriteBatch.Draw(_wallTexture , new Rectangle(_screenWidth - _wallThickness , 0 , _wallThickness , _screenHeight) , Color.White) ;  // 绘制右侧墙壁

        _spriteBatch.Draw(_level1PlatformTexture , _level1PlatformPosition , Color.White) ;  // 绘制第一层平台
        _spriteBatch.Draw(_level2PlatformTexture , _level2PlatformPosition , Color.White) ;  // 绘制第二层平台
        _spriteBatch.Draw(_level3PlatformTexture , _level3PlatformPosition , Color.White) ;  // 绘制第三层平台
        _spriteBatch.Draw(_level4PlatformTexture , _level4PlatformPosition , Color.White) ;  // 绘制第四层平台
        _spriteBatch.Draw(_level5PlatformTexture , _level5PlatformPosition , Color.White) ;  // 绘制第五层平台

        _spriteBatch.Draw(_iceSwampTexture , _iceSwampPosition , Color.White) ;  // 绘制冰沼泽
        _spriteBatch.Draw(_fireSwampTexture , _fireSwampPosition , Color.White) ;  // 绘制火沼泽
        _spriteBatch.Draw(_iceSurfaceTexture , _iceSurfacePosition , Color.White) ;  // 绘制冰面

        _spriteBatch.Draw(_winZoneTexture , _winZonePosition , Color.White) ;  // 绘制胜利区域
        _spriteBatch.Draw(_spikeTexture , _puzzleManager.SpikePosition , Color.White) ;  // 绘制尖刺
        _spriteBatch.Draw(_boxTexture , _boxPosition , Color.White) ;          // 绘制箱子
        _spriteBatch.Draw(_movingPlatformTexture , _puzzleManager.MovingPlatformPosition , Color.White) ;  // 绘制移动平台
        
        foreach(var collectPos in _collectiblePositions)             // 遍历收集物
        {
            _spriteBatch.Draw(_collectibleTexture , collectPos , Color.White) ;  // 绘制收集物
        }

        Color plateColor = _interactionsManager.IsPressurePlateActive ? Color.LightGreen : Color.Green ;  // 压力板颜色
        _spriteBatch.Draw(_pressurePlateTexture , _pressurePlatePosition , plateColor) ;  // 绘制压力板
        
        Color leverColor = _interactionsManager.IsLeverOn ? Color.LightGreen : Color.Red ;  // 杠杆颜色
        _spriteBatch.Draw(_leverTexture , _leverPosition , leverColor) ;    // 绘制杠杆
 
        if(!_interactionsManager.IsDoorOpen)                         // 第一道门未打开
        {
            _spriteBatch.Draw(_doorTexture , _doorPosition , Color.White) ;  // 绘制第一道门
        }
        
        if(!_interactionsManager.IsDoor2Open)                        // 第二道门未打开
        {
            _spriteBatch.Draw(_door2Texture , _door2Position , Color.White) ;  // 绘制第二道门
        }

        _spriteBatch.Draw(_player1.Texture , _player1.Position , _player1.PlayerColor) ;  // 绘制玩家1
        _spriteBatch.Draw(_player2.Texture , _player2.Position , _player2.PlayerColor) ;  // 绘制玩家2

        Color leftColor = Color.White ;                               // 左侧平台默认颜色
        Color rightColor = Color.White ;                              // 右侧平台默认颜色
        
        if(_hoverLeftPlatformPosition.Y != _hoverLeftPlatformStart.Y)  // 左侧平台移动中
        {
            leftColor = new Color(200 , 230 , 255) ;                  // 淡蓝色发光
        }
        
        if(_hoverRightPlatformPosition.Y != _hoverRightPlatformStart.Y)  // 右侧平台移动中
        {
            rightColor = new Color(200 , 230 , 255) ;                 // 淡蓝色发光
        }
        
        _spriteBatch.Draw(_hoverPlatformTexture , _hoverLeftPlatformPosition , leftColor) ;  // 绘制左侧平台
        _spriteBatch.Draw(_hoverPlatformTexture , _hoverRightPlatformPosition , rightColor) ;  // 绘制右侧平台

        _spriteBatch.Draw(_mirrorTexture , 
                        new Vector2(_mirrorPosition.X + _mirrorTexture.Width / 2 , _mirrorPosition.Y + _mirrorTexture.Height / 2) , 
                        null , 
                        Color.White , 
                        _puzzleManager.MirrorRotation , 
                        new Vector2(_mirrorTexture.Width / 2 , _mirrorTexture.Height / 2) , 
                        1.0f , 
                        SpriteEffects.None , 
                        0f) ;                                          // 绘制镜子（带旋转）

        Color switchColor = _puzzleManager.IsMirrorSwitchActive ? Color.Cyan : Color.LightBlue ;  // 镜子开关颜色
        _spriteBatch.Draw(_mirrorSwitchTexture , _mirrorSwitchPosition , switchColor) ;  // 绘制镜子开关

        Color laserSwitchColor = _puzzleManager.IsLaserOn ? Color.Lime : Color.Green ;    // 激光开关颜色
        Vector2 laserSwitchDrawPos = new Vector2(_laserStartPosition.X - 10 , _laserStartPosition.Y - 10) ;  // 激光开关绘制位置
        _spriteBatch.Draw(_laserSwitchTexture , laserSwitchDrawPos , laserSwitchColor) ;  // 绘制激光开关

        if(_puzzleManager.IsLaserOn)                                 // 激光开启
        {
            Vector2 laserToMirror = _mirrorPosition - _laserStartPosition ;  // 激光到镜子向量
            float laserLength1 = laserToMirror.Length() ;            // 第一段激光长度
            _spriteBatch.Draw(_laserTexture , 
                            new Rectangle((int)_laserStartPosition.X , (int)_laserStartPosition.Y , (int)laserLength1 , 3) , 
                            null , 
                            Color.Red , 
                            (float)Math.Atan2(laserToMirror.Y , laserToMirror.X) , 
                            Vector2.Zero , 
                            SpriteEffects.None , 
                            0f) ;                                     // 绘制第一段激光
            
            Vector2 mirrorToEnd = _puzzleManager.LaserEndPosition - _mirrorPosition ;  // 镜子到终点向量
            float laserLength2 = mirrorToEnd.Length() ;            // 第二段激光长度
            
            if(laserLength2 > 5f)                                  // 第二段激光足够长
            {
                _spriteBatch.Draw(_laserTexture , 
                                new Rectangle((int)_mirrorPosition.X , (int)_mirrorPosition.Y , (int)laserLength2 , 3) , 
                                null , 
                                Color.Red , 
                                (float)Math.Atan2(mirrorToEnd.Y , mirrorToEnd.X) , 
                                Vector2.Zero , 
                                SpriteEffects.None , 
                                0f) ;                               // 绘制第二段激光
            }
        }
        
        Color targetColor = _puzzleManager.IsLaserHitTarget ? Color.Green : Color.Red ;  // 目标颜色
        _spriteBatch.Draw(_laserTexture , new Rectangle((int)_laserTargetPosition.X , (int)_laserTargetPosition.Y , 60 , 30) , targetColor) ;  // 绘制激光目标
        
        Color bluePortalColor = _interactionsManager.IsLeverOn ? Color.White : new Color(100 , 100 , 100 , 150) ;  // 蓝色传送门颜色
        Color orangePortalColor = _interactionsManager.IsLeverOn ? Color.White : new Color(100 , 100 , 100 , 150) ;  // 橙色传送门颜色

        _spriteBatch.Draw(_bluePortalTexture , _bluePortal1Position , bluePortalColor) ;  // 绘制蓝色传送门1
        _spriteBatch.Draw(_bluePortalTexture , _bluePortal2Position , bluePortalColor) ;  // 绘制蓝色传送门2
        _spriteBatch.Draw(_orangePortalTexture , _orangePortal1Position , orangePortalColor) ;  // 绘制橙色传送门1
        _spriteBatch.Draw(_orangePortalTexture , _orangePortal2Position , orangePortalColor) ;  // 绘制橙色传送门2

        _spriteBatch.Draw(_steamPlatformTexture , _steamPlatformPosition , Color.White) ;  // 绘制蒸汽平台

        _spriteBatch.End() ;                                         // 结束绘制
        base.Draw(gameTime) ;                                       // 调用基类绘制
    }
}