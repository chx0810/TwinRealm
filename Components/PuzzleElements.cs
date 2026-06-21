using Microsoft.Xna.Framework ;           // XNA核心框架，提供Vector2、Rectangle等
using Microsoft.Xna.Framework.Graphics ; // 图形相关，提供Texture2D
using System ;                           // 系统基础命名空间
using System.Collections.Generic ;       // 集合类，提供List<>
using System.Diagnostics ;               // 调试相关

namespace 双生秘境.Components ;           // 组件命名空间

public class PuzzleElements             // 谜题元素静态类 - 处理各种机关效果
{
    // 处理沼泽效果
    public static void HandleSwampEffects(Player player1 , Player player2 , 
                                         Rectangle iceSwampRect , Rectangle fireSwampRect , 
                                         Action resetLevel)  // 重置关卡的回调函数
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形

        // 检测火人踩冰沼泽或冰人踩火沼泽
        if((player1Rect.Intersects(iceSwampRect) && player1.IsFireCharacter) || 
           (player2Rect.Intersects(fireSwampRect) && !player2.IsFireCharacter))
        {
            resetLevel() ;  // 触发重置关卡
            return ;        // 提前返回
        }
    }

    // 处理尖刺陷阱
    public static void HandleSpikeTrap(Player player1 , Player player2 , 
                                       Rectangle spikeRect , Action resetLevel)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形

        // 检测玩家是否碰到尖刺
        if(player1Rect.Intersects(spikeRect) || player2Rect.Intersects(spikeRect))
        {
            resetLevel() ;  // 触发重置关卡
            return ;        // 提前返回
        }
    }

    // 处理冰面效果
    public static void HandleIceSurface(Player player1 , Player player2 , 
                                        Rectangle iceSurfaceRect , Rectangle iceSurfaceExpandedRect , 
                                        ref float currentSpeedP1 , ref float currentSpeedP2 , 
                                        float normalSpeed)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形

        bool p1OnIce = player1Rect.Intersects(iceSurfaceExpandedRect) ;  // 玩家1在冰面范围内（宽松检测）
        bool p2OnIce = player2Rect.Intersects(iceSurfaceExpandedRect) ;  // 玩家2在冰面范围内（宽松检测）

        bool p1TouchingIce = player1Rect.Intersects(iceSurfaceRect) ;    // 玩家1实际接触冰面（精确检测）
        bool p2TouchingIce = player2Rect.Intersects(iceSurfaceRect) ;    // 玩家2实际接触冰面（精确检测）

        // 处理玩家1的冰面效果
        if(p1OnIce)
        {
            // 火人在冰面上加速(40f)，冰人在冰面上减速(0.1f * normalSpeed)
            currentSpeedP1 = player1.IsFireCharacter ? 40f : normalSpeed * 0.1f ;

            // 玩家从上方接近冰面但未实际接触
            if(!p1TouchingIce && player1.Velocity.Y > 0)  // 玩家正在下落
            {
                float distanceToIce = iceSurfaceRect.Top - player1Rect.Bottom ;  // 计算到冰面的距离

                // 如果距离很近（在10像素内）
                if(distanceToIce < 10 && distanceToIce > -5)
                {
                    // 将玩家精准放置在冰面上
                    player1.Position = new Vector2(player1.Position.X , iceSurfaceRect.Top - player1.Texture.Height) ;
                    player1.Velocity = new Vector2(player1.Velocity.X , 0) ;  // 停止垂直移动
                    player1.IsOnGround = true ;                             // 标记为在地面
                }
            }
        }
        else  // 玩家1不在冰面上
        {
            currentSpeedP1 = normalSpeed ;  // 恢复正常速度
        }

        // 处理玩家2的冰面效果（逻辑同玩家1）
        if(p2OnIce)
        {
            currentSpeedP2 = player2.IsFireCharacter ? 40f : normalSpeed * 0.1f ;

            if(!p2TouchingIce && player2.Velocity.Y > 0)
            {
                float distanceToIce = iceSurfaceRect.Top - player2Rect.Bottom ;

                if(distanceToIce < 10 && distanceToIce > -5)
                {
                    player2.Position = new Vector2(player2.Position.X , iceSurfaceRect.Top - player2.Texture.Height) ;
                    player2.Velocity = new Vector2(player2.Velocity.X , 0) ;
                    player2.IsOnGround = true ;
                }
            }
        }
        else  // 玩家2不在冰面上
        {
            currentSpeedP2 = normalSpeed ;  // 恢复正常速度
        }
    }

    // 处理磁悬浮平台物理
    public static void HandleHoverPlatformPhysics(Player player1 , Player player2 , Vector2 boxPosition , Texture2D boxTexture ,
                                                  ref Vector2 hoverLeftPlatformPosition , ref Vector2 hoverRightPlatformPosition , 
                                                  Vector2 hoverLeftPlatformStart , Vector2 hoverRightPlatformStart ,
                                                  Texture2D hoverPlatformTexture , float hoverPlatformSpeed)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , 
                                         boxTexture.Width , boxTexture.Height) ;  // 箱子碰撞矩形

        Rectangle leftPlatformRect = new Rectangle((int)hoverLeftPlatformPosition.X , (int)hoverLeftPlatformPosition.Y , 
                                                  hoverPlatformTexture.Width , hoverPlatformTexture.Height) ;  // 左平台矩形
        Rectangle rightPlatformRect = new Rectangle((int)hoverRightPlatformPosition.X , (int)hoverRightPlatformPosition.Y , 
                                                   hoverPlatformTexture.Width , hoverPlatformTexture.Height) ;  // 右平台矩形
        
        // 创建宽松的碰撞检测区域（扩大5像素）
        Rectangle leftExpanded = new Rectangle((int)hoverLeftPlatformPosition.X - 5 , (int)hoverLeftPlatformPosition.Y - 5 , 
                                             hoverPlatformTexture.Width + 10 , hoverPlatformTexture.Height + 10) ;
        Rectangle rightExpanded = new Rectangle((int)hoverRightPlatformPosition.X - 5 , (int)hoverRightPlatformPosition.Y - 5 , 
                                              hoverPlatformTexture.Width + 10 , hoverPlatformTexture.Height + 10) ;

        float playerWeight = 1.0f ;  // 玩家重量
        float boxWeight = 0.5f ;     // 箱子重量（较轻）

        float leftTotalWeight = 0f ;   // 左平台总重量
        float rightTotalWeight = 0f ;  // 右平台总重量

        // 计算左平台上的总重量
        if(player1Rect.Intersects(leftExpanded)) leftTotalWeight += playerWeight ;  // 玩家1在左平台
        if(player2Rect.Intersects(leftExpanded)) leftTotalWeight += playerWeight ;  // 玩家2在左平台
        if(boxRect.Intersects(leftExpanded)) leftTotalWeight += boxWeight ;         // 箱子在左平台

        // 计算右平台上的总重量
        if(player1Rect.Intersects(rightExpanded)) rightTotalWeight += playerWeight ;  // 玩家1在右平台
        if(player2Rect.Intersects(rightExpanded)) rightTotalWeight += playerWeight ;  // 玩家2在右平台
        if(boxRect.Intersects(rightExpanded)) rightTotalWeight += boxWeight ;         // 箱子在右平台

        float weightDifference = leftTotalWeight - rightTotalWeight ;  // 计算重量差

        float minPlatformY = 500 ;  // 平台最低Y坐标
        float maxPlatformY = 700 ;  // 平台最高Y坐标

        // 左侧较重的情况
        if(weightDifference > 0.05f)
        {
            if(hoverLeftPlatformPosition.Y < maxPlatformY)  // 左平台还能下降
            {
                hoverLeftPlatformPosition.Y += hoverPlatformSpeed ;  // 左平台下降
            }
            if(hoverRightPlatformPosition.Y > minPlatformY)  // 右平台还能上升
            {
                hoverRightPlatformPosition.Y -= hoverPlatformSpeed ;  // 右平台上升
            }
        }
        // 右侧较重的情况
        else if(weightDifference < -0.05f)
        {
            if(hoverRightPlatformPosition.Y < maxPlatformY)  // 右平台还能下降
            {
                hoverRightPlatformPosition.Y += hoverPlatformSpeed ;  // 右平台下降
            }
            if(hoverLeftPlatformPosition.Y > minPlatformY)  // 左平台还能上升
            {
                hoverLeftPlatformPosition.Y -= hoverPlatformSpeed ;  // 左平台上升
            }
        } 
        // 重量平衡的情况
        else
        {
            float centerY = 600 ;                    // 平台中心Y坐标
            float returnSpeed = hoverPlatformSpeed * 0.3f ;  // 归中速度（较慢）

            // 左平台归中处理
            if(hoverLeftPlatformPosition.Y > centerY)  // 平台在中心下方
            {
                hoverLeftPlatformPosition.Y -= returnSpeed ;  // 向上移动
            }
            else if(hoverLeftPlatformPosition.Y < centerY)  // 平台在中心上方
            {
                hoverLeftPlatformPosition.Y += returnSpeed ;  // 向下移动
            }

            // 右平台归中处理（逻辑同左平台）
            if(hoverRightPlatformPosition.Y > centerY)
            {
                hoverRightPlatformPosition.Y -= returnSpeed ;  // 向上移动
            }
            else if(hoverRightPlatformPosition.Y < centerY)
            {
                hoverRightPlatformPosition.Y += returnSpeed ;  // 向下移动
            }
        }

        // 限制平台Y坐标在范围内
        hoverLeftPlatformPosition.Y = MathHelper.Clamp(hoverLeftPlatformPosition.Y , minPlatformY , maxPlatformY) ;
        hoverRightPlatformPosition.Y = MathHelper.Clamp(hoverRightPlatformPosition.Y , minPlatformY , maxPlatformY) ;
    }

    // 处理磁悬浮平台碰撞检测
    public static void HandleHoverPlatformCollision(Player player1 , Player player2 , 
                                                   ref Vector2 boxPosition , Texture2D boxTexture ,
                                                   ref Vector2 boxVelocity , ref bool isBoxOnGround ,
                                                   Vector2 hoverLeftPlatformPosition , Vector2 hoverRightPlatformPosition ,
                                                   Texture2D hoverPlatformTexture)
    {
        // 创建左右平台的碰撞矩形
        Rectangle leftPlatformRect = new Rectangle((int)hoverLeftPlatformPosition.X , (int)hoverLeftPlatformPosition.Y , 
                                                  hoverPlatformTexture.Width , hoverPlatformTexture.Height) ;
        Rectangle rightPlatformRect = new Rectangle((int)hoverRightPlatformPosition.X , (int)hoverRightPlatformPosition.Y , 
                                                   hoverPlatformTexture.Width , hoverPlatformTexture.Height) ;
        
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , 
                                         boxTexture.Width , boxTexture.Height) ;  // 箱子碰撞矩形
        
        // 玩家1与左平台碰撞检测
        if(player1.GetBounds().Intersects(leftPlatformRect))
        {
            PhysicsHelper.HandleSinglePlatformCollision(player1 , leftPlatformRect) ;  // 调用物理助手处理碰撞
        }
        
        // 玩家1与右平台碰撞检测
        if(player1.GetBounds().Intersects(rightPlatformRect))
        {
            PhysicsHelper.HandleSinglePlatformCollision(player1 , rightPlatformRect) ;  // 调用物理助手处理碰撞
        }
        
        // 玩家2与左平台碰撞检测
        if(player2.GetBounds().Intersects(leftPlatformRect))
        {
            PhysicsHelper.HandleSinglePlatformCollision(player2 , leftPlatformRect) ;  // 调用物理助手处理碰撞
        }
        
        // 玩家2与右平台碰撞检测
        if(player2.GetBounds().Intersects(rightPlatformRect))
        {
            PhysicsHelper.HandleSinglePlatformCollision(player2 , rightPlatformRect) ;  // 调用物理助手处理碰撞
        }
        
        // 箱子与左平台碰撞检测
        if(boxRect.Intersects(leftPlatformRect))
        {
            if(boxVelocity.Y > 0 && boxRect.Bottom > leftPlatformRect.Top)  // 箱子下落碰撞平台顶部
            {
                boxPosition.Y = leftPlatformRect.Top - boxTexture.Height ;  // 调整箱子到平台顶部
                boxVelocity.Y = 0 ;                                         // 停止下落
                isBoxOnGround = true ;                                      // 标记箱子在地面
            }
            else if(boxVelocity.Y < 0 && boxRect.Top < leftPlatformRect.Bottom)  // 箱子上升碰撞平台底部
            {
                boxPosition.Y = leftPlatformRect.Bottom ;  // 调整箱子到平台底部
                boxVelocity.Y = 0 ;                        // 停止上升
            }
        }
        
        // 箱子与右平台碰撞检测
        if(boxRect.Intersects(rightPlatformRect))
        {
            if(boxVelocity.Y > 0 && boxRect.Bottom > rightPlatformRect.Top)  // 箱子下落碰撞平台顶部
            {
                boxPosition.Y = rightPlatformRect.Top - boxTexture.Height ;  // 调整箱子到平台顶部
                boxVelocity.Y = 0 ;                                          // 停止下落
                isBoxOnGround = true ;                                       // 标记箱子在地面
            }
            else if(boxVelocity.Y < 0 && boxRect.Top < rightPlatformRect.Bottom)  // 箱子上升碰撞平台底部
            {
                boxPosition.Y = rightPlatformRect.Bottom ;  // 调整箱子到平台底部
                boxVelocity.Y = 0 ;                         // 停止上升
            }
        }
    }

    // 处理蒸汽平台系统
    public static void HandleSteamPlatform(Player player1 , Player player2 , 
                                           ref Vector2 steamPlatformPosition , Texture2D steamPlatformTexture , 
                                           ref float steamPower , ref bool isSteamActive , 
                                           float screenHeight , int wallThickness , Random random , float deltaTime)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形

        // 创建蒸汽平台的碰撞矩形
        Rectangle platformRect = new Rectangle((int)steamPlatformPosition.X , (int)steamPlatformPosition.Y , 
                                              steamPlatformTexture.Width , steamPlatformTexture.Height) ;

        // 玩家1与蒸汽平台碰撞检测
        if(player1Rect.Intersects(platformRect))
        {
            if(player1.Velocity.Y > 0 && player1Rect.Bottom > platformRect.Top)  // 下落碰撞平台顶部
            {
                player1.Position = new Vector2(player1.Position.X , platformRect.Top - player1.Texture.Height) ;  // 站在平台上
                player1.Velocity = new Vector2(player1.Velocity.X , 0) ;                                          // 停止下落
                player1.IsOnGround = true ;                                                                     // 标记为在地面
            }
            else if(player1.Velocity.Y < 0 && player1Rect.Top < platformRect.Bottom)  // 上升碰撞平台底部
            {
                player1.Position = new Vector2(player1.Position.X , platformRect.Bottom) ;  // 调整到平台下方
                player1.Velocity = new Vector2(player1.Velocity.X , 0) ;                    // 停止上升
            }
        }

        // 玩家2与蒸汽平台碰撞检测
        if(player2Rect.Intersects(platformRect))
        {
            if(player2.Velocity.Y > 0 && player2Rect.Bottom > platformRect.Top)  // 下落碰撞平台顶部
            {
                player2.Position = new Vector2(player2.Position.X , platformRect.Top - player2.Texture.Height) ;  // 站在平台上
                player2.Velocity = new Vector2(player2.Velocity.X , 0) ;                                          // 停止下落
                player2.IsOnGround = true ;                                                                     // 标记为在地面
            }
            else if(player2.Velocity.Y < 0 && player2Rect.Top < platformRect.Bottom)  // 上升碰撞平台底部
            {
                player2.Position = new Vector2(player2.Position.X , platformRect.Bottom) ;  // 调整到平台下方
                player2.Velocity = new Vector2(player2.Velocity.X , 0) ;                    // 停止上升
            }
        }

        // 创建宽松的检测区域（扩大10像素）
        Rectangle expandedPlatformRect = new Rectangle(
            (int)steamPlatformPosition.X - 10 ,   // X坐标向左扩展10像素
            (int)steamPlatformPosition.Y - 10 ,   // Y坐标向上扩展10像素
            steamPlatformTexture.Width + 20 ,     // 宽度增加20像素
            steamPlatformTexture.Height + 20      // 高度增加20像素
        ) ;

        bool isPlayer1OnPlatform = player1Rect.Intersects(expandedPlatformRect) ;  // 玩家1在平台上（宽松检测）
        bool isPlayer2OnPlatform = player2Rect.Intersects(expandedPlatformRect) ;  // 玩家2在平台上（宽松检测）

        isSteamActive = false ;  // 默认蒸汽不激活

        // 双人同时站在平台上
        if(isPlayer1OnPlatform && isPlayer2OnPlatform)
        {
            isSteamActive = true ;                                    // 激活蒸汽
            steamPower = MathHelper.Clamp(steamPower + 0.8f , 0f , 20f) ;  // 增加蒸汽能量（限制在0-20）
            steamPlatformPosition.Y -= 2.0f ;                          // 平台上升（蒸汽推力）
        }
        else  // 单人站在平台上或无人
        {
            steamPower *= 0.85f ;          // 蒸汽能量衰减
            if(steamPower < 0.1f) steamPower = 0f ;  // 能量过低时归零
            steamPlatformPosition.Y += 0.5f ;        // 平台缓慢下降（重力）
        }

        // 限制平台高度范围
        float minHeight = screenHeight - wallThickness - 150 ;  // 最低高度（离底部150像素）
        float maxHeight = screenHeight - wallThickness - 450 ;  // 最高高度（离底部450像素）
        steamPlatformPosition.Y = MathHelper.Clamp(steamPlatformPosition.Y , maxHeight , minHeight) ;  // 限制平台Y坐标
    }
}

// 粒子结构体定义
public struct Particle
{
    public Vector2 Position ;  // 粒子当前位置
    public Vector2 Velocity ;  // 粒子移动速度
    public float Life ;        // 粒子当前生命值（0-1）
    public float MaxLife ;     // 粒子最大生命值
}