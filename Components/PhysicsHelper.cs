using Microsoft.Xna.Framework ;           // XNA核心框架，提供Vector2、Rectangle等
using Microsoft.Xna.Framework.Graphics ; // 图形相关，提供Texture2D
using Microsoft.Xna.Framework.Input ;    // 输入相关，提供KeyboardState
using System ;                           // 系统基础命名空间

namespace 双生秘境.Components ;           // 组件命名空间

public static class PhysicsHelper      // 物理助手静态类 - 提供物理计算和碰撞检测
{
    // 检测线段是否与矩形相交
    public static bool LineIntersectsRect(Vector2 lineStart , Vector2 lineEnd , Rectangle rect)
    {
        // 获取矩形的四个角点
        Vector2[] rectCorners = new Vector2[]
        {
            new Vector2(rect.Left , rect.Top) ,      // 左上角
            new Vector2(rect.Right , rect.Top) ,     // 右上角
            new Vector2(rect.Right , rect.Bottom) ,  // 右下角
            new Vector2(rect.Left , rect.Bottom)    // 左下角
        } ;

        // 检查线段是否与矩形的任一边相交
        for (int i = 0 ; i < 4 ; i++)
        {
            Vector2 a = rectCorners[i] ;            // 当前边的起点
            Vector2 b = rectCorners[(i + 1) % 4] ;  // 当前边的终点（循环到第一边）
            
            // 检测两条线段是否相交
            if (LinesIntersect(lineStart , lineEnd , a , b))
            {
                return true ;  // 找到相交则返回true
            }
        }
        
        return false ;  // 没有边相交
    }

    // 检测两条线段是否相交（使用几何算法）
    public static bool LinesIntersect(Vector2 p1 , Vector2 p2 , Vector2 p3 , Vector2 p4)
    {
        // 计算分母（判断线段是否平行）
        float denominator = ((p4.Y - p3.Y) * (p2.X - p1.X)) - ((p4.X - p3.X) * (p2.Y - p1.Y)) ;
        
        if (denominator == 0) return false ;  // 平行或重合，不相交

        // 计算交点参数（基于线段参数方程）
        float ua = (((p4.X - p3.X) * (p1.Y - p3.Y)) - ((p4.Y - p3.Y) * (p1.X - p3.X))) / denominator ;
        float ub = (((p2.X - p1.X) * (p1.Y - p3.Y)) - ((p2.Y - p1.Y) * (p1.X - p3.X))) / denominator ;

        // 检查交点是否在线段范围内（参数在0-1之间）
        return (ua >= 0 && ua <= 1 && ub >= 0 && ub <= 1) ;
    }

    // 处理玩家与四面墙的碰撞
    public static void HandlePlayerWallCollision(Player player , Rectangle leftWall , Rectangle rightWall , Rectangle topWall , Rectangle bottomWall)
    {
        Rectangle playerRect = player.GetBounds() ;  // 获取玩家碰撞矩形

        // 与左墙碰撞
        if (playerRect.Intersects(leftWall))
        {
            player.Position = new Vector2(leftWall.Right , player.Position.Y) ;  // 调整到墙右侧
            player.Velocity = new Vector2(0 , player.Velocity.Y) ;               // 停止水平移动
        }
        
        // 与右墙碰撞
        if (playerRect.Intersects(rightWall))
        {
            player.Position = new Vector2(rightWall.Left - player.Texture.Width , player.Position.Y) ;  // 调整到墙左侧
            player.Velocity = new Vector2(0 , player.Velocity.Y) ;                                      // 停止水平移动
        }
        
        // 与天花板碰撞
        if (playerRect.Intersects(topWall))
        {
            player.Position = new Vector2(player.Position.X , topWall.Bottom) ;  // 调整到天花板下方
            player.Velocity = new Vector2(player.Velocity.X , 0) ;               // 停止垂直移动
        }
        
        // 与地板碰撞
        if (playerRect.Intersects(bottomWall))
        {
            player.Position = new Vector2(player.Position.X , bottomWall.Top - player.Texture.Height) ;  // 调整到地板上方
            player.Velocity = new Vector2(player.Velocity.X , 0) ;                                       // 停止垂直移动
            player.IsOnGround = true ;                                                                 // 标记为在地面上
        }
        else
        {
            player.IsOnGround = false ;  // 不在地板上则标记为在空中
        }
    }

    // 处理玩家与多个平台的碰撞
    public static void HandlePlayerPlatformCollision(Player player , 
                                                    Rectangle level1Rect , Rectangle level2Rect , Rectangle level3Rect , 
                                                    Rectangle level4Rect , Rectangle level5Rect)
    {
        Rectangle playerRect = player.GetBounds() ;  // 获取玩家碰撞矩形

        // 检测与平台1的碰撞
        if (playerRect.Intersects(level1Rect))
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > level1Rect.Top)  // 下落碰撞平台顶部
            {
                player.Position = new Vector2(player.Position.X , level1Rect.Top - player.Texture.Height) ;  // 站在平台上
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                                       // 停止下落
                player.IsOnGround = true ;                                                                 // 标记为在地面
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < level1Rect.Bottom)  // 上升碰撞平台底部
            {
                player.Position = new Vector2(player.Position.X , level1Rect.Bottom) ;  // 调整到平台下方
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                  // 停止上升
            }
        }

        // 检测与平台2的碰撞（逻辑同平台1）
        if (playerRect.Intersects(level2Rect))
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > level2Rect.Top)
            {
                player.Position = new Vector2(player.Position.X , level2Rect.Top - player.Texture.Height) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
                player.IsOnGround = true ;
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < level2Rect.Bottom)
            {
                player.Position = new Vector2(player.Position.X , level2Rect.Bottom) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
            }
        }

        // 检测与平台3的碰撞（逻辑同平台1）
        if (playerRect.Intersects(level3Rect))
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > level3Rect.Top)
            {
                player.Position = new Vector2(player.Position.X , level3Rect.Top - player.Texture.Height) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
                player.IsOnGround = true ;
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < level3Rect.Bottom)
            {
                player.Position = new Vector2(player.Position.X , level3Rect.Bottom) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
            }
        }

        // 检测与平台4的碰撞（逻辑同平台1）
        if (playerRect.Intersects(level4Rect))
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > level4Rect.Top)
            {
                player.Position = new Vector2(player.Position.X , level4Rect.Top - player.Texture.Height) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
                player.IsOnGround = true ;
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < level4Rect.Bottom)
            {
                player.Position = new Vector2(player.Position.X , level4Rect.Bottom) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
            }
        }

        // 检测与平台5的碰撞（逻辑同平台1）
        if (playerRect.Intersects(level5Rect))
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > level5Rect.Top)
            {
                player.Position = new Vector2(player.Position.X , level5Rect.Top - player.Texture.Height) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
                player.IsOnGround = true ;
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < level5Rect.Bottom)
            {
                player.Position = new Vector2(player.Position.X , level5Rect.Bottom) ;
                player.Velocity = new Vector2(player.Velocity.X , 0) ;
            }
        }
    }

    // 处理箱子与多个平台的碰撞
    public static void HandleBoxCollisionWithPlatforms(ref Vector2 boxPosition , ref Vector2 boxVelocity , ref bool isBoxOnGround ,
                                                      int boxWidth , int boxHeight ,
                                                      Rectangle level1Rect , Rectangle level2Rect , Rectangle level3Rect ,
                                                      Rectangle level4Rect , Rectangle leftPlatformRect , Rectangle rightPlatformRect ,
                                                      Rectangle movingPlatformRect)
    {
        // 分别处理箱子与每个平台的碰撞
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , level1Rect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , level2Rect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , level3Rect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , level4Rect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , leftPlatformRect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , rightPlatformRect) ;
        HandleSingleBoxCollision(ref boxPosition , ref boxVelocity , ref isBoxOnGround , boxWidth , boxHeight , movingPlatformRect) ;
    }

    // 处理箱子与单个平台的碰撞
    private static void HandleSingleBoxCollision(ref Vector2 boxPosition , ref Vector2 boxVelocity , ref bool isBoxOnGround ,
                                                int boxWidth , int boxHeight , Rectangle platformRect)
    {
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , boxWidth , boxHeight) ;  // 创建箱子矩形
        
        if (boxRect.Intersects(platformRect))  // 检测是否与平台相交
        {
            if (boxVelocity.Y > 0 && boxRect.Bottom > platformRect.Top)  // 箱子下落碰撞平台顶部
            {
                boxPosition.Y = platformRect.Top - boxHeight ;  // 调整箱子到底平台顶部
                boxVelocity.Y = 0 ;                             // 停止垂直下落
                isBoxOnGround = true ;                          // 标记箱子在地面上
            }
            else if (boxVelocity.Y < 0 && boxRect.Top < platformRect.Bottom)  // 箱子上升碰撞平台底部
            {
                boxPosition.Y = platformRect.Bottom ;  // 调整箱子到平台底部
                boxVelocity.Y = 0 ;                    // 停止垂直上升
            }
        }
    }

    // 处理箱子与单个平台的碰撞
    public static void HandleBoxCollisionWithPlatform(ref Vector2 boxPosition , ref Vector2 boxVelocity , ref bool isBoxOnGround ,
                                                     int boxWidth , int boxHeight , Rectangle platformRect)
    {
        Rectangle boxRect = new Rectangle((int)boxPosition.X , (int)boxPosition.Y , boxWidth , boxHeight) ;  // 创建箱子矩形
        
        if (boxRect.Intersects(platformRect))  // 检测是否与平台相交
        {
            if (boxVelocity.Y > 0 && boxRect.Bottom > platformRect.Top)  // 箱子下落碰撞平台顶部
            {
                boxPosition.Y = platformRect.Top - boxHeight ;  // 调整箱子到底平台顶部
                boxVelocity.Y = 0 ;                             // 停止垂直下落
                isBoxOnGround = true ;                          // 标记箱子在地面上
            }
            else if (boxVelocity.Y < 0 && boxRect.Top < platformRect.Bottom)  // 箱子上升碰撞平台底部
            {
                boxPosition.Y = platformRect.Bottom ;  // 调整箱子到平台底部
                boxVelocity.Y = 0 ;                    // 停止垂直上升
            }
        }
    }

    // 处理玩家与移动平台的碰撞
    public static void HandleMovingPlatformCollision(Player player , Rectangle playerRect , Rectangle movingPlatformRect)
    {
        if (playerRect.Intersects(movingPlatformRect))  // 检测是否与移动平台相交
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > movingPlatformRect.Top)  // 下落碰撞平台顶部
            {
                player.Position = new Vector2(player.Position.X , movingPlatformRect.Top - player.Texture.Height) ;  // 站在平台上
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                                                // 停止下落
                player.IsOnGround = true ;                                                                          // 标记为在地面
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < movingPlatformRect.Bottom)  // 上升碰撞平台底部
            {
                player.Position = new Vector2(player.Position.X , movingPlatformRect.Bottom) ;  // 调整到平台下方
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                          // 停止上升
            }
        }
    }

    // 处理玩家与单个平台的碰撞
    public static void HandleSinglePlatformCollision(Player player , Rectangle platformRect)
    {
        Rectangle playerRect = player.GetBounds() ;  // 获取玩家碰撞矩形

        if (playerRect.Intersects(platformRect))  // 检测是否与平台相交
        {
            if (player.Velocity.Y > 0 && playerRect.Bottom > platformRect.Top)  // 下落碰撞平台顶部
            {
                player.Position = new Vector2(player.Position.X , platformRect.Top - player.Texture.Height) ;  // 站在平台上
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                                         // 停止下落
                player.IsOnGround = true ;                                                                   // 标记为在地面
            }
            else if (player.Velocity.Y < 0 && playerRect.Top < platformRect.Bottom)  // 上升碰撞平台底部
            {
                player.Position = new Vector2(player.Position.X , platformRect.Bottom) ;  // 调整到平台下方
                player.Velocity = new Vector2(player.Velocity.X , 0) ;                    // 停止上升
            }
        }
    }

    // 处理玩家站在箱子上的情况
    public static void HandlePlayerOnBox(Player player1 , Player player2 , Rectangle boxRect , bool isBoxOnGround)
    {
        Rectangle player1Rect = player1.GetBounds() ;  // 获取玩家1碰撞矩形
        Rectangle player2Rect = player2.GetBounds() ;  // 获取玩家2碰撞矩形

        // 玩家1站在箱子上
        if (player1Rect.Intersects(boxRect) && player1.Velocity.Y > 0 && isBoxOnGround)
        {
            player1.Position = new Vector2(player1.Position.X , boxRect.Top - player1.Texture.Height) ;  // 调整到箱子上方
            player1.Velocity = new Vector2(player1.Velocity.X , 0) ;                                     // 停止下落
            player1.IsOnGround = true ;                                                                // 标记为在地面
        }

        // 玩家2站在箱子上
        if (player2Rect.Intersects(boxRect) && player2.Velocity.Y > 0 && isBoxOnGround)
        {
            player2.Position = new Vector2(player2.Position.X , boxRect.Top - player2.Texture.Height) ;  // 调整到箱子上方
            player2.Velocity = new Vector2(player2.Velocity.X , 0) ;                                     // 停止下落
            player2.IsOnGround = true ;                                                                // 标记为在地面
        }
    }

    // 处理箱子推动逻辑
    public static bool HandleBoxPushing(Player player1 , Player player2 , 
                                        ref Vector2 boxPosition , Texture2D boxTexture ,
                                        Rectangle player1Rect , Rectangle player2Rect , Rectangle boxRect ,
                                        KeyboardState keyboardState , int screenWidth)
    {
        bool wasPushed = false ;  // 记录箱子是否被推动
        
        // 玩家1推动箱子（使用方向键）
        if (player1Rect.Intersects(boxRect) && (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.Right)))
        {
            wasPushed = PushBox(player1 , ref boxPosition , boxTexture , boxRect , player1Rect , 
                    Keys.Left , Keys.Right , keyboardState , screenWidth) ;
        }

        // 玩家2推动箱子（使用WASD键）
        if (player2Rect.Intersects(boxRect) && (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.D)))
        {
            wasPushed |= PushBox(player2 , ref boxPosition , boxTexture , boxRect , player2Rect ,
                    Keys.A , Keys.D , keyboardState , screenWidth) ;
        }
        
        return wasPushed ;  // 返回是否被推动
    }

    // 实际推动箱子的逻辑
    private static bool PushBox(Player player , ref Vector2 boxPosition , Texture2D boxTexture ,
                                Rectangle boxRect , Rectangle playerRect ,
                                Keys leftKey , Keys rightKey , KeyboardState keyboardState , 
                                int screenWidth)
    {
        bool wasPushed = false ;  // 记录是否推动了
        float playerCenterX = player.Position.X + player.Texture.Width / 2 ;  // 玩家中心X坐标
        float boxCenterX = boxPosition.X + boxTexture.Width / 2 ;             // 箱子中心X坐标
        
        // 玩家在箱子左侧并按右键，推动箱子向右
        if (playerCenterX < boxCenterX && keyboardState.IsKeyDown(rightKey))
        {
            boxPosition.X += 2f ;  // 箱子向右移动
            // 限制玩家位置，防止进入箱子
            player.Position = new Vector2(MathHelper.Clamp(player.Position.X , 0 , boxPosition.X - player.Texture.Width) , player.Position.Y) ;
            wasPushed = true ;  // 标记为已推动
        }
        // 玩家在箱子右侧并按左键，推动箱子向左
        else if (playerCenterX > boxCenterX && keyboardState.IsKeyDown(leftKey))
        {
            boxPosition.X -= 2f ;  // 箱子向左移动
            // 限制玩家位置，防止进入箱子
            player.Position = new Vector2(MathHelper.Clamp(player.Position.X , boxPosition.X + boxTexture.Width , screenWidth - player.Texture.Width) , player.Position.Y) ;
            wasPushed = true ;  // 标记为已推动
        }
        
        return wasPushed ;  // 返回推动结果
    }
}