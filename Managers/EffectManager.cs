using Microsoft.Xna.Framework ;           // XNA核心框架，提供Vector2、Color等
using Microsoft.Xna.Framework.Graphics ; // 图形相关，提供Texture2D、SpriteBatch
using System ;                           // 系统基础命名空间
using System.Collections.Generic ;       // 集合类，提供List<>、Dictionary<>

namespace 双生秘境.Managers                 // 管理器命名空间
{
    // 特效类型枚举 - 定义游戏中所有特效种类
    public enum EffectType
    {
        PlayerTrail ,        // 玩家移动轨迹
        VictoryFirework ,    // 胜利烟花
        SwampSteam ,         // 沼泽蒸汽
        CollectReward ,      // 收集奖励
        LandingDust ,        // 落地灰尘
        PushSpark ,          // 推动火花
        DoorOpen ,           // 开门特效
        PortalTeleport ,     // 传送门传送
        LaserHit ,           // 激光击中
        IceSlide ,           // 冰面滑动
        SteamPlatformJet    // 蒸汽平台喷射
    }

    // 游戏特效结构体 - 定义单个特效的所有属性
    public struct GameEffect
    {
        public Vector2 Position ;         // 特效位置
        public Vector2 Velocity ;         // 移动速度
        public Color Color ;              // 特效颜色
        public float Life ;               // 当前生命值
        public float MaxLife ;            // 最大生命值
        public float Scale ;              // 缩放比例
        public EffectType Type ;          // 特效类型
        public bool IsActive ;            // 是否激活
        public float Rotation ;           // 旋转角度
        public float RotationSpeed ;      // 旋转速度
        public float GravityEffect ;      // 重力效果
        public float Friction ;           // 摩擦力
        public float AlphaMultiplier ;    // 透明度乘数
    }

    // 特效配置类 - 存储不同类型特效的参数
    public class EffectConfig
    {
        public int ParticleCount ;    // 粒子数量
        public float LifeTime ;       // 生命周期
        public float BaseScale ;      // 基础缩放
        public float SpawnChance ;    // 生成概率
        public float Gravity ;        // 重力
        public float Friction ;       // 摩擦力
        public float StartSpeed ;     // 初始速度
        public float SpreadAngle ;    // 扩散角度
    }

    // 特效管理器类 - 管理所有游戏特效的创建、更新和绘制
    public class EffectManager
    {
        private List<GameEffect> _effects ;                       // 特效列表
        private Random _random ;                                   // 随机数生成器
        private Texture2D _effectTexture ;                        // 默认特效纹理（圆形）
        private GraphicsDevice _graphicsDevice ;                  // 图形设备
        private Dictionary<EffectType , EffectConfig> _effectConfigs ; // 特效配置字典
        private const int MAX_EFFECTS = 800 ;                     // 最大特效数量
        private int _currentEffectCount = 0 ;                     // 当前特效数量
        private Dictionary<string , Texture2D> _effectTextures ;   // 特效纹理字典
        private int _effectsCreatedThisFrame = 0 ;                // 本帧创建的特效数量
        private float _debugTimer = 0f ;                          // 调试计时器
        
        // 构造函数 - 初始化特效管理器
        public EffectManager(GraphicsDevice graphicsDevice)
        {
            _graphicsDevice = graphicsDevice ;                    // 保存图形设备
            _effects = new List<GameEffect>() ;                   // 初始化特效列表
            _random = new Random() ;                              // 初始化随机数生成器
            _effectTextures = new Dictionary<string , Texture2D>() ; // 初始化纹理字典
            
            CreateEffectTextures() ;                              // 创建特效纹理
            InitializeEffectConfigs() ;                           // 初始化特效配置
        }
        
        // 创建特效纹理 - 生成各种形状的纹理
        private void CreateEffectTextures()
        {
            _effectTexture = CreateCircleTexture(4 , Color.White) ;     // 创建圆形纹理
            _effectTextures["star"] = CreateStarTexture(6 , Color.White) ; // 创建星星纹理
            _effectTextures["spark"] = CreateSparkTexture(3 , Color.White) ; // 创建火花纹理
            _effectTextures["smoke"] = CreateSmokeTexture(8 , Color.White) ; // 创建烟雾纹理
        }
        
        // 创建圆形纹理
        private Texture2D CreateCircleTexture(int size , Color color)
        {
            int textureSize = size * 2 ;                          // 纹理尺寸为直径
            Texture2D texture = new Texture2D(_graphicsDevice , textureSize , textureSize) ; // 创建纹理
            Color[] colors = new Color[textureSize * textureSize] ; // 颜色数组
            
            float radius = size - 0.5f ;                          // 圆半径（留0.5像素边缘）
            Vector2 center = new Vector2(size , size) ;            // 圆心位置
            
            for(int y = 0 ; y < textureSize ; y++)                 // 遍历所有像素行
            {
                for(int x = 0 ; x < textureSize ; x++)             // 遍历所有像素列
                {
                    float distance = Vector2.Distance(new Vector2(x , y) , center) ; // 计算到圆心的距离
                    if(distance <= radius)                       // 在圆内
                    {
                        float alpha = 1.0f - MathHelper.Clamp((distance - radius + 1.0f) / 1.0f , 0f , 1f) ; // 计算透明度（边缘透明）
                        colors[y * textureSize + x] = new Color(color , alpha) ; // 设置带透明度的颜色
                    }
                    else
                    {
                        colors[y * textureSize + x] = Color.Transparent ; // 圆外透明
                    }
                }
            }
            
            texture.SetData(colors) ;                             // 将颜色数据设置到纹理
            return texture ;                                      // 返回创建的纹理
        }
        
        // 创建星星纹理
        private Texture2D CreateStarTexture(int size , Color color)
        {
            int textureSize = size * 4 ;                          // 纹理尺寸
            Texture2D texture = new Texture2D(_graphicsDevice , textureSize , textureSize) ; // 创建纹理
            Color[] colors = new Color[textureSize * textureSize] ; // 颜色数组
            
            Vector2 center = new Vector2(textureSize / 2f , textureSize / 2f) ; // 星星中心
            int points = 5 ;                                      // 五角星有5个点
            float innerRadius = size * 0.4f ;                     // 内半径
            float outerRadius = size * 0.8f ;                     // 外半径
            
            for(int y = 0 ; y < textureSize ; y++)                 // 遍历所有像素
            {
                for(int x = 0 ; x < textureSize ; x++)
                {
                    Vector2 point = new Vector2(x , y) ;           // 当前像素位置
                    float distance = Vector2.Distance(point , center) ; // 到中心的距离
                    float angle = (float)Math.Atan2(point.Y - center.Y , point.X - center.X) ; // 当前角度
                    float anglePerPoint = MathHelper.TwoPi / points ; // 每个角的角度间隔
                    float currentAngle = (angle + MathHelper.Pi / 2) % MathHelper.TwoPi ; // 调整角度（从顶部开始）
                    int pointIndex = (int)(currentAngle / anglePerPoint) ; // 当前在第几个角
                    float pointAngle = pointIndex * anglePerPoint ; // 当前角的基准角度
                    
                    // 计算当前角度对应的半径（内半径和外半径交替）
                    float radius = (currentAngle - pointAngle) < anglePerPoint / 2 ? 
                        MathHelper.Lerp(outerRadius , innerRadius , (currentAngle - pointAngle) / (anglePerPoint / 2)) : // 外到内
                        MathHelper.Lerp(innerRadius , outerRadius , (currentAngle - pointAngle - anglePerPoint / 2) / (anglePerPoint / 2)) ; // 内到外
                    
                    if(distance <= radius + 0.5f)                // 在星星范围内
                    {
                        float alpha = 1.0f - MathHelper.Clamp((distance - radius) / 1.5f , 0f , 1f) ; // 边缘透明
                        colors[y * textureSize + x] = new Color(color , alpha) ; // 设置颜色
                    }
                    else
                    {
                        colors[y * textureSize + x] = Color.Transparent ; // 范围外透明
                    }
                }
            }
            
            texture.SetData(colors) ;                             // 设置纹理数据
            return texture ;                                      // 返回纹理
        }
        
        // 创建火花纹理（X形）
        private Texture2D CreateSparkTexture(int length , Color color)
        {
            Texture2D texture = new Texture2D(_graphicsDevice , length * 2 , length * 2) ; // 创建纹理
            Color[] colors = new Color[length * 2 * length * 2] ; // 颜色数组
            
            for(int i = 0 ; i < colors.Length ; i++)              // 遍历所有像素
            {
                int x = i % (length * 2) ;                       // 计算x坐标
                int y = i / (length * 2) ;                       // 计算y坐标
                
                // 判断是否在X形上（主对角线或副对角线）
                if(Math.Abs(x - y) < 2 || Math.Abs((length * 2 - 1 - x) - y) < 2)
                {
                    float alpha = 1.0f - (float)Math.Abs(x - y) / 2f ; // 中心最亮，边缘透明
                    colors[i] = new Color(color , alpha) ;        // 设置颜色
                }
                else
                {
                    colors[i] = Color.Transparent ;              // 非X形部分透明
                }
            }
            
            texture.SetData(colors) ;                             // 设置纹理数据
            return texture ;                                      // 返回纹理
        }
        
        // 创建烟雾纹理（带噪波效果）
        private Texture2D CreateSmokeTexture(int size , Color color)
        {
            int textureSize = size * 2 ;                          // 纹理尺寸
            Texture2D texture = new Texture2D(_graphicsDevice , textureSize , textureSize) ; // 创建纹理
            Color[] colors = new Color[textureSize * textureSize] ; // 颜色数组
            
            Vector2 center = new Vector2(textureSize / 2f , textureSize / 2f) ; // 中心位置
            
            for(int y = 0 ; y < textureSize ; y++)                 // 遍历所有像素
            {
                for(int x = 0 ; x < textureSize ; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x , y) , center) ; // 到中心的距离
                    float noise = (float)_random.NextDouble() * 0.3f ; // 随机噪波值
                    
                    if(distance <= size + noise)                 // 在烟雾范围内（带噪波）
                    {
                        float alpha ;
                        if(distance < size * 0.5f)               // 中心区域
                            alpha = 0.8f ;                        // 中心较亮
                        else                                     // 边缘区域
                            alpha = 0.8f * (1.0f - (distance - size * 0.5f) / (size * 0.5f)) ; // 边缘渐暗
                        
                        alpha *= 0.9f + noise * 0.2f ;            // 添加噪波影响
                        colors[y * textureSize + x] = new Color(color , alpha) ; // 设置颜色
                    }
                    else
                    {
                        colors[y * textureSize + x] = Color.Transparent ; // 范围外透明
                    }
                }
            }
            
            texture.SetData(colors) ;                             // 设置纹理数据
            return texture ;                                      // 返回纹理
        }
        
        // 初始化特效配置 - 为每种特效类型设置参数
        private void InitializeEffectConfigs()
        {
            _effectConfigs = new Dictionary<EffectType , EffectConfig> // 创建配置字典
            {
                [EffectType.PlayerTrail] = new EffectConfig      // 玩家移动轨迹配置
                {
                    ParticleCount = 3 ,                           // 每次生成3个粒子
                    LifeTime = 0.4f ,                             // 生命周期0.4秒
                    BaseScale = 0.4f ,                            // 基础缩放0.4
                    SpawnChance = 0.4f ,                          // 40%生成概率
                    Gravity = 0.08f ,                             // 重力影响
                    Friction = 0.88f ,                            // 摩擦力
                    StartSpeed = 0.5f ,                           // 初始速度
                    SpreadAngle = 60f                             // 扩散角度60度
                } ,
                
                [EffectType.VictoryFirework] = new EffectConfig  // 胜利烟花配置
                {
                    ParticleCount = 1000 ,                          // 1000个粒子
                    LifeTime = 4.5f ,                             // 4.5秒生命周期
                    BaseScale = 2.0f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.05f ,                             // 重力
                    Friction = 0.95f ,                            // 摩擦力
                    StartSpeed = 6.0f ,                           // 高速扩散
                    SpreadAngle = 360f                            // 全向扩散
                } ,
                
                [EffectType.SwampSteam] = new EffectConfig       // 沼泽蒸汽配置
                {
                    ParticleCount = 4 ,                           // 4个粒子
                    LifeTime = 1.2f ,                             // 1.2秒生命周期
                    BaseScale = 0.5f ,                            // 基础缩放
                    SpawnChance = 0.6f ,                          // 60%生成概率
                    Gravity = -0.06f ,                            // 负重力（向上飘）
                    Friction = 0.93f ,                            // 较小摩擦力
                    StartSpeed = 0.8f ,                           // 初始速度
                    SpreadAngle = 45f                             // 45度扩散
                } ,
                
                [EffectType.CollectReward] = new EffectConfig    // 收集奖励配置
                {
                    ParticleCount = 20 ,                          // 20个粒子
                    LifeTime = 1.0f ,                             // 1秒生命周期
                    BaseScale = 0.6f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.18f ,                             // 重力
                    Friction = 0.85f ,                            // 摩擦力
                    StartSpeed = 2.5f ,                           // 初始速度
                    SpreadAngle = 360f                            // 全向扩散
                } ,
                
                [EffectType.LandingDust] = new EffectConfig      // 落地灰尘配置
                {
                    ParticleCount = 15 ,                          // 15个粒子
                    LifeTime = 0.8f ,                             // 0.8秒生命周期
                    BaseScale = 0.5f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.2f ,                              // 较大重力
                    Friction = 0.8f ,                             // 较大摩擦力
                    StartSpeed = 1.5f ,                           // 初始速度
                    SpreadAngle = 180f                            // 向上半圆扩散
                } ,
                
                [EffectType.PushSpark] = new EffectConfig        // 推动火花配置
                {
                    ParticleCount = 8 ,                           // 8个粒子
                    LifeTime = 0.3f ,                             // 短生命周期
                    BaseScale = 0.3f ,                            // 较小缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.05f ,                             // 小重力
                    Friction = 0.7f ,                             // 较大摩擦力
                    StartSpeed = 2.0f ,                           // 初始速度
                    SpreadAngle = 90f                             // 90度扩散
                } ,
                
                [EffectType.DoorOpen] = new EffectConfig         // 开门特效配置
                {
                    ParticleCount = 30 ,                          // 30个粒子
                    LifeTime = 1.5f ,                             // 1.5秒生命周期
                    BaseScale = 0.5f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.05f ,                             // 小重力
                    Friction = 0.9f ,                             // 较小摩擦力
                    StartSpeed = 1.0f ,                           // 初始速度
                    SpreadAngle = 180f                            // 向上扩散
                } ,
                
                [EffectType.PortalTeleport] = new EffectConfig   // 传送门特效配置
                {
                    ParticleCount = 40 ,                          // 40个粒子
                    LifeTime = 1.0f ,                             // 1秒生命周期
                    BaseScale = 0.4f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.0f ,                              // 无重力
                    Friction = 0.95f ,                            // 很小摩擦力
                    StartSpeed = 3.0f ,                           // 高速
                    SpreadAngle = 360f                            // 全向扩散
                } ,
                
                [EffectType.LaserHit] = new EffectConfig         // 激光击中配置
                {
                    ParticleCount = 25 ,                          // 25个粒子
                    LifeTime = 0.5f ,                             // 0.5秒生命周期
                    BaseScale = 0.5f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = 0.1f ,                              // 重力
                    Friction = 0.85f ,                            // 摩擦力
                    StartSpeed = 2.0f ,                           // 初始速度
                    SpreadAngle = 360f                            // 全向扩散
                } ,
                
                [EffectType.IceSlide] = new EffectConfig         // 冰面滑动配置
                {
                    ParticleCount = 5 ,                           // 5个粒子
                    LifeTime = 0.6f ,                             // 0.6秒生命周期
                    BaseScale = 0.3f ,                            // 较小缩放
                    SpawnChance = 0.7f ,                          // 70%生成概率
                    Gravity = 0.02f ,                             // 很小重力
                    Friction = 0.92f ,                            // 较小摩擦力
                    StartSpeed = 1.0f ,                           // 初始速度
                    SpreadAngle = 120f                            // 120度扩散
                } ,
                
                [EffectType.SteamPlatformJet] = new EffectConfig // 蒸汽平台喷射配置
                {
                    ParticleCount = 10 ,                          // 10个粒子
                    LifeTime = 1.0f ,                             // 1秒生命周期
                    BaseScale = 0.4f ,                            // 基础缩放
                    SpawnChance = 1.0f ,                          // 100%生成
                    Gravity = -0.1f ,                             // 负重力（向上）
                    Friction = 0.9f ,                             // 较小摩擦力
                    StartSpeed = 1.5f ,                           // 初始速度
                    SpreadAngle = 60f                             // 60度扩散
                }
            } ;
        }
        
        // 创建玩家移动轨迹特效
        public void CreatePlayerTrail(Vector2 playerPosition , bool isFireCharacter , Vector2 velocity = default)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.9f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.PlayerTrail] ; // 获取配置
            if(_random.NextDouble() > config.SpawnChance) return ; // 根据概率判断是否生成
            
            // 根据玩家类型选择颜色
            Color trailColor = isFireCharacter ? 
                new Color(255 , 100 , 50 , 200) :                   // 火人：橙红色
                new Color(100 , 200 , 255 , 200) ;                  // 冰人：蓝青色
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                float offsetX = (float)(_random.NextDouble() - 0.5) * 12f ; // 随机X偏移
                float offsetY = (float)(_random.NextDouble() - 0.5) * 6f ;  // 随机Y偏移
                float velInfluence = MathHelper.Clamp(velocity.Length() * 0.1f , 0f , 1f) ; // 速度影响因子
                float speedMod = 0.5f + velInfluence * 1.5f ;              // 速度修正
                
                GameEffect effect = CreateBaseEffect(config , playerPosition + new Vector2(offsetX , offsetY)) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)(_random.NextDouble() - 0.5) * config.StartSpeed * speedMod , // 随机水平速度
                    isFireCharacter ? -0.8f - (float)_random.NextDouble() * speedMod * 0.5f  // 火人向上飘
                                   :  0.2f + (float)_random.NextDouble() * speedMod * 0.3f   // 冰人向下沉
                ) ;
                effect.Color = trailColor ;                       // 设置颜色
                effect.Type = EffectType.PlayerTrail ;            // 设置类型
                effect.AlphaMultiplier = 0.8f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建胜利烟花特效
        public void CreateVictoryFirework(Vector2 centerPosition)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.8f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.VictoryFirework] ; // 获取配置
            
            // 烟花颜色数组
            Color[] fireworkColors = {
                new Color(255 , 50 , 50 , 220) ,                     // 红色
                new Color(50 , 255 , 50 , 220) ,                     // 绿色
                new Color(50 , 50 , 255 , 220) ,                     // 蓝色
                new Color(255 , 255 , 50 , 220) ,                    // 黄色
                new Color(255 , 50 , 255 , 220) ,                    // 紫色
                new Color(50 , 255 , 255 , 220)                      // 青色
            } ;
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                Color particleColor = fireworkColors[_random.Next(fireworkColors.Length)] ; // 随机颜色
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机角度
                float speed = config.StartSpeed * (0.7f + (float)_random.NextDouble() * 0.6f) ; // 随机速度
                
                GameEffect effect = CreateBaseEffect(config , centerPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed ,              // 根据角度计算X速度
                    (float)Math.Sin(angle) * speed               // 根据角度计算Y速度
                ) ;
                effect.Color = particleColor ;                    // 设置颜色
                effect.Type = EffectType.VictoryFirework ;        // 设置类型
                effect.Rotation = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机旋转角度
                effect.RotationSpeed = (float)(_random.NextDouble() - 0.5) * 0.15f ; // 随机旋转速度
                effect.AlphaMultiplier = 1.0f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建沼泽蒸汽特效
        public void CreateSwampSteam(Vector2 swampPosition , bool isHotSwamp)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.9f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.SwampSteam] ;  // 获取配置
            if(_random.NextDouble() > config.SpawnChance) return ; // 根据概率判断是否生成
            
            // 根据沼泽类型选择颜色
            Color steamColor = isHotSwamp ? 
                new Color(255 , 150 , 50 , 150) :                   // 热沼泽：橙黄色
                new Color(150 , 200 , 255 , 150) ;                  // 冷沼泽：蓝青色
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                GameEffect effect = CreateBaseEffect(config , swampPosition + new Vector2(
                    (float)(_random.NextDouble() - 0.5) * 35f ,  // 随机X位置
                    (float)_random.NextDouble() * -15f          // 随机Y位置（向上偏移）
                )) ;
                effect.Velocity = new Vector2(
                    (float)(_random.NextDouble() - 0.5) * 0.4f , // 随机水平速度
                    isHotSwamp ? -1.0f - (float)_random.NextDouble() * 0.6f // 热沼泽上升快
                               : -0.6f - (float)_random.NextDouble() * 0.4f  // 冷沼泽上升慢
                ) ;
                effect.Color = steamColor ;                       // 设置颜色
                effect.Type = EffectType.SwampSteam ;             // 设置类型
                effect.Scale *= 0.8f + (float)_random.NextDouble() * 1.0f ; // 随机缩放
                effect.AlphaMultiplier = 0.6f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建收集奖励特效
        public void CreateCollectReward(Vector2 collectPosition)
        {
            var config = _effectConfigs[EffectType.CollectReward] ; // 获取配置
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                float goldness = 0.7f + (float)_random.NextDouble() * 0.3f ; // 金色程度
                Color rewardColor = new Color(
                    (byte)(255 * goldness) ,                      // R通道（金色）
                    (byte)(215 * goldness) ,                      // G通道（金色）
                    (byte)(0 * goldness) ,                        // B通道（金色）
                    (byte)220                                    // 透明度
                ) ;
                
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机角度
                float speed = config.StartSpeed * (0.8f + (float)_random.NextDouble() * 0.4f) ; // 随机速度
                
                GameEffect effect = CreateBaseEffect(config , collectPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed ,              // X速度
                    (float)Math.Sin(angle) * speed               // Y速度
                ) ;
                effect.Color = rewardColor ;                      // 设置颜色
                effect.Type = EffectType.CollectReward ;          // 设置类型
                effect.Rotation = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机旋转
                effect.RotationSpeed = (float)(_random.NextDouble() - 0.5) * 0.2f ; // 随机旋转速度
                effect.AlphaMultiplier = 1.0f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建落地灰尘特效
        public void CreateLandingDust(Vector2 landPosition , float impactForce)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.9f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.LandingDust] ; // 获取配置
            int particleCount = (int)(config.ParticleCount * MathHelper.Clamp(impactForce * 0.1f , 0.5f , 2f)) ; // 根据冲击力调整粒子数量
            
            for(int i = 0 ; i < particleCount ; i++)              // 生成指定数量的粒子
            {
                Color dustColor = new Color(180 , 160 , 140 , 200) ; // 灰尘颜色（棕色）
                float angle = MathHelper.Pi * (0.3f + (float)_random.NextDouble() * 0.4f) ; // 角度（主要向上）
                float speed = config.StartSpeed * (0.5f + (float)_random.NextDouble() * impactForce * 0.2f) ; // 根据冲击力调整速度
                
                GameEffect effect = CreateBaseEffect(config , landPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed * (float)(_random.NextDouble() - 0.5) * 2f , // 随机水平速度
                    (float)Math.Sin(angle) * speed * -1f          // 垂直向上速度
                ) ;
                effect.Color = dustColor ;                        // 设置颜色
                effect.Type = EffectType.LandingDust ;            // 设置类型
                effect.Scale *= 0.5f + (float)_random.NextDouble() * 0.7f ; // 随机缩放
                effect.AlphaMultiplier = 0.8f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建推动火花特效
        public void CreatePushSpark(Vector2 pushPosition , Vector2 pushDirection)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.9f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.PushSpark] ;   // 获取配置
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                Color sparkColor = new Color(255 , 200 , 100 , 220) ; // 火花颜色（橙黄色）
                float angle = (float)Math.Atan2(pushDirection.Y , pushDirection.X) + // 根据推动方向确定角度
                    (float)(_random.NextDouble() - 0.5) * MathHelper.ToRadians(config.SpreadAngle) ; // 加上随机偏移
                float speed = config.StartSpeed * (0.5f + (float)_random.NextDouble() * 0.5f) ; // 随机速度
                
                GameEffect effect = CreateBaseEffect(config , pushPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed ,              // X速度
                    (float)Math.Sin(angle) * speed               // Y速度
                ) ;
                effect.Color = sparkColor ;                       // 设置颜色
                effect.Type = EffectType.PushSpark ;              // 设置类型
                effect.Life *= 0.5f + (float)_random.NextDouble() * 0.5f ; // 随机生命周期
                effect.AlphaMultiplier = 1.0f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建开门特效
        public void CreateDoorOpen(Vector2 doorPosition)
        {
            var config = _effectConfigs[EffectType.DoorOpen] ;    // 获取配置
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                Color doorColor = new Color(200 , 200 , 255 , 180) ; // 门颜色（淡蓝色）
                float angle = (float)_random.NextDouble() * MathHelper.Pi ; // 角度（向上）
                float speed = config.StartSpeed * (0.5f + (float)_random.NextDouble() * 0.5f) ; // 随机速度
                
                GameEffect effect = CreateBaseEffect(config , doorPosition + new Vector2(15 , 50)) ; // 创建基础特效（从门底部开始）
                effect.Velocity = new Vector2(
                    (float)(_random.NextDouble() - 0.5) * speed * 0.5f , // 随机水平速度
                    (float)Math.Sin(angle) * speed * -1f          // 垂直向上速度
                ) ;
                effect.Color = doorColor ;                        // 设置颜色
                effect.Type = EffectType.DoorOpen ;               // 设置类型
                effect.Scale *= 0.3f + (float)_random.NextDouble() * 0.7f ; // 随机缩放
                effect.AlphaMultiplier = 0.7f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建传送门传送特效
        public void CreatePortalTeleport(Vector2 portalPosition , bool isBluePortal)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.8f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.PortalTeleport] ; // 获取配置
            Color portalColor = isBluePortal ? 
                new Color(100 , 150 , 255 , 180) :                   // 蓝色传送门
                new Color(255 , 150 , 50 , 180) ;                     // 橙色传送门
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机角度
                float distance = (float)_random.NextDouble() * 30f ;          // 随机距离
                float speed = config.StartSpeed * (0.3f + (float)_random.NextDouble() * 0.7f) ; // 随机速度
                
                Vector2 spawnPos = portalPosition + new Vector2(
                    (float)Math.Cos(angle) * distance ,           // 计算生成位置X
                    (float)Math.Sin(angle) * distance            // 计算生成位置Y
                ) ;
                
                GameEffect effect = CreateBaseEffect(config , spawnPos) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed ,              // X速度（径向向外）
                    (float)Math.Sin(angle) * speed               // Y速度（径向向外）
                ) ;
                effect.Color = portalColor ;                      // 设置颜色
                effect.Type = EffectType.PortalTeleport ;         // 设置类型
                effect.Rotation = angle ;                         // 旋转角度与移动方向一致
                effect.RotationSpeed = (float)(_random.NextDouble() - 0.5) * 0.3f ; // 随机旋转速度
                effect.AlphaMultiplier = 0.8f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建激光击中特效
        public void CreateLaserHit(Vector2 hitPosition)
        {
            var config = _effectConfigs[EffectType.LaserHit] ;    // 获取配置
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                Color laserColor = new Color(255 , 50 , 50 , 200) ;  // 激光颜色（红色）
                float angle = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机角度
                float speed = config.StartSpeed * (0.8f + (float)_random.NextDouble() * 0.4f) ; // 随机速度
                
                GameEffect effect = CreateBaseEffect(config , hitPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)Math.Cos(angle) * speed ,              // X速度
                    (float)Math.Sin(angle) * speed               // Y速度
                ) ;
                effect.Color = laserColor ;                       // 设置颜色
                effect.Type = EffectType.LaserHit ;               // 设置类型
                effect.Life *= 0.7f + (float)_random.NextDouble() * 0.3f ; // 随机生命周期
                effect.AlphaMultiplier = 1.0f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建冰面滑动特效
        public void CreateIceSlide(Vector2 slidePosition , Vector2 slideDirection)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.95f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.IceSlide] ;    // 获取配置
            if(_random.NextDouble() > config.SpawnChance) return ; // 根据概率判断是否生成
            
            Color iceColor = new Color(150 , 220 , 255 , 160) ;      // 冰面颜色（淡蓝色）
            
            for(int i = 0 ; i < config.ParticleCount ; i++)       // 生成指定数量的粒子
            {
                float offset = (float)(_random.NextDouble() - 0.5) * 20f ; // 随机水平偏移
                float perpendicular = slideDirection.Y != 0 ? slideDirection.X : -slideDirection.Y ; // 计算垂直方向
                
                GameEffect effect = CreateBaseEffect(config , slidePosition + 
                    new Vector2(perpendicular * offset , (float)_random.NextDouble() * -10f)) ; // 在滑动方向两侧生成
                
                effect.Velocity = new Vector2(
                    slideDirection.X * 0.5f + (float)(_random.NextDouble() - 0.5) * 0.3f , // 沿滑动方向的速度
                    -0.3f - (float)_random.NextDouble() * 0.3f          // 向上飘浮
                ) ;
                effect.Color = iceColor ;                         // 设置颜色
                effect.Type = EffectType.IceSlide ;               // 设置类型
                effect.Scale *= 0.5f + (float)_random.NextDouble() * 0.8f ; // 随机缩放
                effect.AlphaMultiplier = 0.6f ;                   // 透明度乘数
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建蒸汽平台喷射特效
        public void CreateSteamPlatformJet(Vector2 platformBottomPosition , float steamPower)
        {
            if(_currentEffectCount > MAX_EFFECTS * 0.9f) return ; // 特效数量过多时不创建
            
            var config = _effectConfigs[EffectType.SteamPlatformJet] ; // 获取配置
            int particleCount = (int)(config.ParticleCount * MathHelper.Clamp(steamPower * 0.1f , 0.2f , 1.5f)) ; // 根据蒸汽强度调整数量
            
            for(int i = 0 ; i < particleCount ; i++)              // 生成指定数量的粒子
            {
                Color steamColor = new Color(
                    (byte)(180 + _random.Next(50)) ,              // R通道（随机）
                    (byte)(220 + _random.Next(35)) ,              // G通道（随机）
                    (byte)(255) ,                                 // B通道（固定）
                    (byte)(140 + _random.Next(60))               // A通道（随机）
                ) ;
                
                Vector2 spawnPosition = platformBottomPosition + new Vector2(
                    (float)(_random.NextDouble() - 0.5) * 35f ,  // 随机X位置
                    0f                                          // 从平台底部开始
                ) ;
                
                GameEffect effect = CreateBaseEffect(config , spawnPosition) ; // 创建基础特效
                effect.Velocity = new Vector2(
                    (float)(_random.NextDouble() - 0.5) * 1.2f , // 随机水平速度
                    2.5f + (float)_random.NextDouble() * steamPower * 0.3f // 垂直速度（根据蒸汽强度调整）
                ) ;
                effect.Color = steamColor ;                       // 设置颜色
                effect.Type = EffectType.SteamPlatformJet ;       // 设置类型
                effect.Scale *= 0.5f + (float)_random.NextDouble() * 1.0f ; // 随机缩放
                effect.AlphaMultiplier = 0.7f + steamPower * 0.05f ; // 根据蒸汽强度调整透明度
                effect.GravityEffect = 0.08f ;                    // 重力效果
                effect.Friction = 0.85f ;                         // 摩擦力
                effect.Rotation = (float)_random.NextDouble() * MathHelper.TwoPi ; // 随机旋转
                effect.RotationSpeed = (float)(_random.NextDouble() - 0.5) * 0.2f ; // 随机旋转速度
                
                _effects.Add(effect) ;                            // 添加到列表
                _currentEffectCount++ ;                           // 计数加1
                _effectsCreatedThisFrame++ ;                      // 本帧创建计数加1
            }
        }
        
        // 创建基础特效 - 根据配置生成基础特效
        private GameEffect CreateBaseEffect(EffectConfig config , Vector2 position)
        {
            return new GameEffect
            {
                Position = position ,                             // 设置位置
                Velocity = Vector2.Zero ,                         // 速度初始为零
                Color = Color.White ,                             // 默认白色
                Life = config.LifeTime * (0.7f + (float)_random.NextDouble() * 0.6f) , // 随机生命周期
                MaxLife = config.LifeTime ,                       // 最大生命周期
                Scale = config.BaseScale * (0.7f + (float)_random.NextDouble() * 0.6f) , // 随机缩放
                Type = EffectType.PlayerTrail ,                   // 默认类型（后续会修改）
                IsActive = true ,                                 // 激活状态
                Rotation = 0f ,                                   // 初始无旋转
                RotationSpeed = 0f ,                              // 初始无旋转速度
                GravityEffect = config.Gravity ,                  // 重力效果
                Friction = config.Friction ,                      // 摩擦力
                AlphaMultiplier = 1.0f                           // 透明度乘数
            } ;
        }
        
        // 更新所有特效
        public void Update(float deltaTime)
        {
            _effectsCreatedThisFrame = 0 ;                        // 重置本帧创建计数
            _debugTimer += deltaTime ;                            // 更新调试计时器
            if(_debugTimer > 5f)                                 // 每5秒重置
            {
                _debugTimer = 0f ;                                // 重置计时器
            }
            
            for(int i = _effects.Count - 1 ; i >= 0 ; i--)         // 倒序遍历（便于删除）
            {
                GameEffect effect = _effects[i] ;                 // 获取特效
                
                if(!effect.IsActive || effect.Life <= 0)         // 检查是否应删除
                {
                    _effects.RemoveAt(i) ;                        // 从列表中移除
                    _currentEffectCount-- ;                       // 计数减1
                    continue ;                                    // 继续下一个
                }
                
                effect.Position += effect.Velocity ;              // 更新位置
                effect.Velocity.Y += effect.GravityEffect ;       // 应用重力
                effect.Velocity *= effect.Friction ;              // 应用摩擦力
                effect.Rotation += effect.RotationSpeed ;         // 更新旋转
                effect.Life -= deltaTime ;                        // 减少生命值
                UpdateEffectBehavior(ref effect , deltaTime) ;     // 更新特效行为
                _effects[i] = effect ;                            // 保存更新后的特效
            }
        }
        
        // 更新特效行为 - 根据类型应用特殊行为
        private void UpdateEffectBehavior(ref GameEffect effect , float deltaTime)
        {
            switch(effect.Type)                                  // 根据特效类型
            {
                case EffectType.PlayerTrail :                     // 玩家轨迹
                    effect.Scale *= 0.98f ;                       // 逐渐缩小
                    break ;
                case EffectType.VictoryFirework :                 // 胜利烟花
                    float pulse = 0.8f + 0.2f * (float)Math.Sin(effect.Life * 15f) ; // 脉动效果
                    effect.AlphaMultiplier = pulse ;              // 应用脉动透明度
                    break ;
                case EffectType.SwampSteam :                      // 沼泽蒸汽
                    effect.Scale *= 1.01f ;                       // 逐渐扩大
                    break ;
                case EffectType.CollectReward :                   // 收集奖励
                    effect.RotationSpeed *= 1.02f ;               // 旋转加速
                    break ;
                case EffectType.SteamPlatformJet :                // 蒸汽平台喷射
                    effect.Scale *= 1.03f ;                       // 逐渐扩大
                    break ;
            }
        }
        
        // 绘制所有特效
        public void Draw(SpriteBatch spriteBatch)
        {
            foreach(var effect in _effects)                      // 遍历所有特效
            {
                if(!effect.IsActive) continue ;                   // 跳过非激活的特效
                
                float lifeRatio = effect.Life / effect.MaxLife ;  // 计算生命比例
                float alpha = lifeRatio * effect.AlphaMultiplier ; // 计算基础透明度
                
                // 根据特效类型调整透明度曲线
                if(effect.Type == EffectType.PlayerTrail || effect.Type == EffectType.SwampSteam)
                {
                    alpha *= lifeRatio ;                          // 线性淡出
                }
                else if(effect.Type == EffectType.VictoryFirework)
                {
                    alpha *= 1.0f - (1.0f - lifeRatio) * (1.0f - lifeRatio) ; // 平滑淡出
                }
                
                Color drawColor = new Color(effect.Color , alpha) ; // 创建带透明度的颜色
                Texture2D texture = _effectTexture ;              // 默认使用圆形纹理
                Vector2 origin = new Vector2(2 , 2) ;              // 默认原点（圆形纹理中心）
                
                // 根据特效类型选择纹理
                switch(effect.Type)
                {
                    case EffectType.CollectReward :               // 收集奖励
                        if(_effectTextures.ContainsKey("star"))  // 检查是否有星星纹理
                        {
                            texture = _effectTextures["star"] ;   // 使用星星纹理
                            origin = new Vector2(texture.Width / 2f , texture.Height / 2f) ; // 设置纹理中心为原点
                        }
                        break ;
                    case EffectType.PushSpark :                   // 推动火花
                        if(_effectTextures.ContainsKey("spark")) // 检查是否有火花纹理
                        {
                            texture = _effectTextures["spark"] ;  // 使用火花纹理
                            origin = new Vector2(texture.Width / 2f , texture.Height / 2f) ; // 设置纹理中心为原点
                        }
                        break ;
                    case EffectType.SwampSteam :                  // 沼泽蒸汽
                    case EffectType.SteamPlatformJet :            // 蒸汽平台喷射
                        if(_effectTextures.ContainsKey("smoke")) // 检查是否有烟雾纹理
                        {
                            texture = _effectTextures["smoke"] ;  // 使用烟雾纹理
                            origin = new Vector2(texture.Width / 2f , texture.Height / 2f) ; // 设置纹理中心为原点
                        }
                        break ;
                }
                
                // 绘制特效
                spriteBatch.Draw(
                    texture ,                                     // 使用的纹理
                    effect.Position ,                             // 绘制位置
                    null ,                                        // 源矩形（使用整个纹理）
                    drawColor ,                                   // 颜色（含透明度）
                    effect.Rotation ,                             // 旋转角度
                    origin ,                                      // 旋转原点
                    effect.Scale ,                                // 缩放比例
                    SpriteEffects.None ,                          // 镜像效果（无）
                    0f                                           // 深度（0为最前）
                ) ;
            }
        }
        
        // 清除所有特效
        public void Clear()
        {
            _effects.Clear() ;                                    // 清空特效列表
            _currentEffectCount = 0 ;                             // 重置计数器
            _effectsCreatedThisFrame = 0 ;                        // 重置本帧创建计数
        }
        
        // 清除指定类型的特效
        public void ClearType(EffectType type)
        {
            _effects.RemoveAll(e => e.Type == type) ;             // 移除指定类型的所有特效
            _currentEffectCount = _effects.Count ;                // 更新计数器
        }
        
        // 获取特效总数
        public int GetEffectCount()
        {
            return _currentEffectCount ;                          // 返回当前特效数量
        }

        // 获取指定类型的特效数量
        public int GetEffectCount(EffectType type)
        {
            int count = 0 ;                                       // 初始化计数
            foreach(var effect in _effects)                      // 遍历所有特效
            {
                if(effect.Type == type)                          // 检查类型匹配
                    count++ ;                                     // 计数加1
            }
            return count ;                                        // 返回计数
        }
    }
}