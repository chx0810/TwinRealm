using Microsoft.Xna.Framework ;      // XNA核心框架，提供MathHelper等
using Microsoft.Xna.Framework.Audio ; // 音频相关，提供SoundEffect、AudioChannels
using System ;                       // 系统基础命名空间
using System.Collections.Generic ;   // 集合类，提供Dictionary<>

namespace 双生秘境.Managers            // 管理器命名空间
{
    public class SoundManager         // 音效管理器类 - 动态生成和管理游戏音效
    {
        private Dictionary<string , SoundEffect> _sounds ;  // 音效字典，键为音效名称，值为SoundEffect对象
        private Random _random ;                            // 随机数生成器（用于音效生成）
        private float _masterVolume = 0.7f ;                // 主音量控制（0.0-1.0）
        
        // 构造函数
        public SoundManager()
        {
            _sounds = new Dictionary<string , SoundEffect>() ;  // 初始化音效字典
            _random = new Random() ;                           // 初始化随机数生成器
            GenerateAllSounds() ;                             // 生成所有音效
        }
        
        // 生成所有音效
        private void GenerateAllSounds()
        {
            _sounds["jump"] = GenerateJumpSound() ;      // 生成跳跃音效
            _sounds["collect"] = GenerateCollectSound() ; // 生成收集物品音效
            _sounds["switch"] = GenerateSwitchSound() ;   // 生成开关音效
            _sounds["door_open"] = GenerateDoorOpenSound() ; // 生成开门音效
            _sounds["win"] = GenerateWinSound() ;         // 生成胜利音效
            _sounds["reset"] = GenerateResetSound() ;     // 生成重置音效
            _sounds["steam"] = GenerateSteamSound() ;     // 生成蒸汽音效
        }
        
        // 生成跳跃音效（短促、上滑音效）
        private SoundEffect GenerateJumpSound()
        {
            int sampleRate = 22050 ;      // 采样率：22050Hz（标准游戏音效采样率）
            float duration = 0.25f ;      // 音效时长：0.25秒
            int sampleCount = (int)(sampleRate * duration) ;  // 总采样数 = 采样率 × 时长
            byte[] data = new byte[sampleCount * 2] ;         // 创建音频数据数组（16位音频，每个样本2字节）
            
            for(int i = 0 ; i < sampleCount ; i++)  // 生成每个采样点
            {
                float time = (float)i / sampleRate ;  // 当前时间（秒）
                float mainFreq = 440f + time * 400f ; // 主频率：从440Hz开始，随时间升高400Hz（上滑效果）
                float mainAmp = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * time) ;  // 主音正弦波
                float harmonic1 = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * 2f * time) * 0.3f ;  // 二次谐波（倍频）
                float harmonic2 = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * 0.5f * time) * 0.2f ;  // 次谐波（半频）
                float amplitude = (mainAmp + harmonic1 + harmonic2) * 0.5f ;  // 混合所有波形
                float attack = MathHelper.Min(1.0f , time * 100f) ;  // 起音阶段：快速达到最大音量
                float decay = 1.0f - MathHelper.Max(0f , (time - 0.05f) * 5f) ;  // 衰减阶段：快速衰减
                float release = 1.0f - MathHelper.Max(0f , (time - 0.15f) * 10f) ;  // 释音阶段：最后衰减
                amplitude *= attack * decay * release ;  // 应用包络（音量变化曲线）
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;  // 限制振幅在-1到1之间
                short sample = (short)(amplitude * 12000) ;  // 将振幅转换为16位音频样本值（±12000）
                data[i * 2] = (byte)(sample & 0xFF) ;  // 存储低字节
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;  // 存储高字节
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;  // 创建单声道音效
        }
        
        // 生成收集物品音效（明亮、有颤音效果）
        private SoundEffect GenerateCollectSound()
        {
            int sampleRate = 22050 ;      // 采样率
            float duration = 0.4f ;       // 音效时长：0.4秒
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float mainFreq = 880f ;  // 主频率：880Hz（高音）
                float mainAmp = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * time) ;
                float overtone1 = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * 2f * time) * 0.4f ;  // 二倍频泛音
                float overtone2 = (float)Math.Sin(2 * MathHelper.Pi * mainFreq * 3f * time) * 0.2f ;  // 三倍频泛音
                float amplitude = (mainAmp + overtone1 + overtone2) * 0.6f ;  // 混合波形
                float attack = MathHelper.Min(1.0f , time * 50f) ;  // 起音
                float decay = 1.0f - MathHelper.Max(0f , (time - 0.1f) * 3f) ;  // 衰减
                amplitude *= attack * decay ;  // 应用包络
                float vibrato = (float)Math.Sin(2 * MathHelper.Pi * 8f * time) * 0.1f + 1f ;  // 颤音效果（频率轻微波动）
                amplitude *= vibrato ;  // 应用颤音
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 10000) ;  // 样本值±10000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 生成开关音效（两个短促点击声）
        private SoundEffect GenerateSwitchSound()
        {
            int sampleRate = 22050 ;
            float duration = 0.2f ;  // 短音效：0.2秒
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float click1 = 0f ;  // 第一个点击声
                float click2 = 0f ;  // 第二个点击声
                
                // 在0-0.05秒生成第一个点击声
                if(time < 0.05f)
                {
                    float freq1 = 660f ;  // 高频率
                    click1 = (float)Math.Sin(2 * MathHelper.Pi * freq1 * time) * 0.8f ;
                }
                
                // 在0.08-0.15秒生成第二个点击声（稍晚）
                if(time > 0.08f && time < 0.15f)
                {
                    float freq2 = 330f ;  // 低频率
                    click2 = (float)Math.Sin(2 * MathHelper.Pi * freq2 * (time - 0.08f)) * 0.6f ;
                }
                
                float amplitude = click1 + click2 ;  // 合并两个点击声
                float envelope = 1.0f - (time / duration) ;  // 线性衰减包络
                amplitude *= envelope * envelope ;  // 平方衰减（更快的衰减）
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 8000) ;  // 样本值±8000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 生成开门音效（低沉、有摩擦噪音）
        private SoundEffect GenerateDoorOpenSound()
        {
            int sampleRate = 22050 ;
            float duration = 0.7f ;  // 较长音效：0.7秒
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float lowFreq = 55f ;  // 低频（低沉声）
                float lowAmp = (float)Math.Sin(2 * MathHelper.Pi * lowFreq * time) * 0.7f ;
                float midFreq = 110f ;  // 中频
                float midAmp = (float)Math.Sin(2 * MathHelper.Pi * midFreq * time) * 0.5f ;
                float highFreq = 880f ;  // 高频（摩擦声）
                float highAmp = (float)Math.Sin(2 * MathHelper.Pi * highFreq * time) * 0.3f ;
                float amplitude = lowAmp + midAmp + highAmp ;  // 混合低中高频
                float attack = MathHelper.Min(1.0f , time * 10f) ;  // 较慢的起音
                float sustain = 1.0f ;  // 持续段
                float release = 1.0f - MathHelper.Max(0f , (time - duration * 0.6f) * 5f) ;  // 释音
                amplitude *= attack * sustain * release * 0.8f ;  // 应用ADSR包络
                float noise = (float)(_random.NextDouble() * 2 - 1) * 0.1f * (1.0f - time / duration) ;  // 随机噪音（渐弱）
                amplitude += noise ;  // 添加噪音模拟摩擦声
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 12000) ;  // 样本值±12000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 生成胜利音效（欢快旋律）
        private SoundEffect GenerateWinSound()
        {
            int sampleRate = 22050 ;
            float duration = 2.0f ;  // 最长音效：2秒
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float[] melodyFreqs = { 523.25f , 587.33f , 659.25f , 698.46f , 783.99f , 880f , 987.77f , 1046.5f } ;  // C大调音阶频率
                int noteIndex = (int)(time * 4f) % melodyFreqs.Length ;  // 每0.25秒切换一个音符
                float noteTime = time % 0.25f ;  // 当前音符内的相对时间
                float melody = (float)Math.Sin(2 * MathHelper.Pi * melodyFreqs[noteIndex] * noteTime) * 0.5f ;  // 主旋律
                float harmony = (float)Math.Sin(2 * MathHelper.Pi * melodyFreqs[noteIndex] * 0.5f * noteTime) * 0.3f ;  // 和声（低八度）
                float sparkle = (float)Math.Sin(2 * MathHelper.Pi * 2000f * time) * 0.2f ;  // 高频闪烁效果
                float amplitude = melody + harmony + sparkle ;  // 混合所有声音
                float envelope = 1.0f ;  // 包络控制
                if(time < 0.5f)  // 前0.5秒淡入
                    envelope = MathHelper.Min(1.0f , time * 4f) ;
                else if(time > duration - 0.5f)  // 最后0.5秒淡出
                    envelope = 1.0f - (time - (duration - 0.5f)) * 2f ;
                amplitude *= envelope * 0.7f ;  // 应用包络
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 15000) ;  // 较大的样本值±15000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 生成重置音效（下滑音效）
        private SoundEffect GenerateResetSound()
        {
            int sampleRate = 22050 ;
            float duration = 0.5f ;
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float startFreq = 660f ;  // 起始频率
                float endFreq = 220f ;    // 结束频率（下滑）
                float currentFreq = startFreq + (endFreq - startFreq) * (time / duration) ;  // 线性下降的频率
                float mainAmp = (float)Math.Sin(2 * MathHelper.Pi * currentFreq * time) * 0.7f ;  // 主音
                float vibrato = (float)Math.Sin(2 * MathHelper.Pi * 5f * time) * 0.1f + 1f ;  // 轻微颤音
                float amplitude = mainAmp * vibrato ;  // 应用颤音
                float envelope = 1.0f - (time / duration) ;  // 线性衰减
                amplitude *= envelope ;  // 应用包络
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 9000) ;  // 样本值±9000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 生成蒸汽音效（噪音+低频+高频混合）
        private SoundEffect GenerateSteamSound()
        {
            int sampleRate = 22050 ;
            float duration = 1.0f ;
            int sampleCount = (int)(sampleRate * duration) ;
            byte[] data = new byte[sampleCount * 2] ;
            
            for(int i = 0 ; i < sampleCount ; i++)
            {
                float time = (float)i / sampleRate ;
                float noise = (float)(_random.NextDouble() * 2 - 1) * 0.5f ;  // 随机噪音（模拟气流声）
                float rumble = (float)Math.Sin(2 * MathHelper.Pi * 80f * time) * 0.3f ;  // 低频隆隆声
                float hiss = (float)Math.Sin(2 * MathHelper.Pi * 1200f * time) * 0.2f ;  // 中高频嘶嘶声
                float jet = (float)Math.Sin(2 * MathHelper.Pi * 3000f * time) * 0.1f ;  // 高频喷射声
                float amplitude = (noise + rumble + hiss + jet) * 0.6f ;  // 混合所有声音
                float envelope = 1.0f ;
                float fluctuation = (float)Math.Sin(2 * MathHelper.Pi * 2f * time) * 0.3f + 0.7f ;  // 音量波动（2Hz）
                envelope *= fluctuation ;  // 应用波动
                envelope *= 1.0f - MathHelper.Max(0f , (time - 0.7f) * 3f) ;  // 最后0.3秒淡出
                amplitude *= envelope ;  // 应用包络
                amplitude = MathHelper.Clamp(amplitude , -1f , 1f) ;
                short sample = (short)(amplitude * 8000) ;  // 样本值±8000
                data[i * 2] = (byte)(sample & 0xFF) ;
                data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF) ;
            }
            
            return new SoundEffect(data , sampleRate , AudioChannels.Mono) ;
        }
        
        // 通用播放音效方法
        public void Play(string name , float volume = 1.0f)
        {
            if(_sounds.ContainsKey(name) && _sounds[name] != null)  // 检查音效是否存在
            {
                try
                {
                    _sounds[name].Play(_masterVolume * volume , 0f , 0f) ;  // 播放音效（无音高变化，无声道平衡）
                }
                catch(Exception ex)  // 捕获并忽略播放异常
                {
                }
            }
        }
        
        // 播放带随机音高的音效（用于避免重复感）
        public void PlayRandomPitch(string name , float volume = 1.0f , 
                                   float minPitch = -0.1f , float maxPitch = 0.1f)
        {
            if(_sounds.ContainsKey(name) && _sounds[name] != null)
            {
                try
                {
                    float randomPitch = minPitch + (float)_random.NextDouble() * (maxPitch - minPitch) ;  // 生成随机音高
                    _sounds[name].Play(_masterVolume * volume , randomPitch , 0f) ;  // 播放带随机音高的音效
                }
                catch(Exception ex)  // 捕获并忽略播放异常
                {
                }
            }
        }
        
        // 便捷播放方法（封装常用音效）
        public void PlayJump() => PlayRandomPitch("jump" , 0.8f) ;  // 播放跳跃音效（随机音高）
        public void PlayCollect() => PlayRandomPitch("collect" , 0.9f , -0.05f , 0.05f) ;  // 播放收集音效（较小音高变化）
        public void PlaySwitch() => Play("switch" , 0.7f) ;  // 播放开关音效（固定音高）
        public void PlayDoorOpen() => Play("door_open" , 0.8f) ;  // 播放开门音效
        public void PlayWin() => Play("win" , 1.0f) ;  // 播放胜利音效（最大音量）
        public void PlayReset() => Play("reset" , 0.6f) ;  // 播放重置音效
        public void PlaySteam() => Play("steam" , 0.5f) ;  // 播放蒸汽音效
    }
}