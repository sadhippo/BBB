# 🎮 Enemy Tweaking Guide

## 🚀 **Flying Enemy Changes**
- **Speed reduced**: From 150 to 80 (47% slower)
- **New stats system**: All enemy stats are now centralized and easy to modify

## 🎛️ **Real-Time Enemy Adjustment Hotkeys**

### **Flying Enemy Specific**
- **F1**: Make flying enemies 20% slower
- **F2**: Make flying enemies 25% faster  
- **F3**: Make flying enemies 20% weaker (less health)
- **F4**: Make flying enemies 25% stronger (more health)

### **Global Difficulty**
- **F5**: Easy Mode (enemies: 70% health, 80% damage, 80% speed, +20% XP)
- **F6**: Hard Mode (enemies: 150% health, 130% damage, 120% speed, +50% XP)
- **F7**: Reset all enemy stats to defaults

## 📊 **EnemyStats.cs System**

### **Current Flying Enemy Stats**
```csharp
Health = 50f
Damage = 20f  
Speed = 80f (reduced from 150f)
XPValue = 2
Size = 24
BaseColor = Color.Orange
```

### **Easy Code Modifications**

#### **Make All Enemies Slower**
```csharp
EnemyStats.MakeAllEnemiesSlower(0.5f); // 50% speed
```

#### **Make All Enemies Weaker**
```csharp
EnemyStats.MakeAllEnemiesWeaker(0.7f); // 70% health
```

#### **Increase XP Rewards**
```csharp
EnemyStats.IncreaseAllXPRewards(1.5f); // 150% XP
```

#### **Individual Stat Changes**
```csharp
EnemyStats.FlyingEnemy.Speed = 60f;     // Set specific speed
EnemyStats.FlyingEnemy.Health = 30f;    // Set specific health
EnemyStats.FlyingEnemy.Damage = 15f;    // Set specific damage
```

## 🔧 **Adding New Enemy Types**

The system is ready for new enemy types! Just add them to `EnemyStats.cs`:

```csharp
public static class NewEnemyType
{
    public static float Health = 100f;
    public static float Damage = 25f;
    public static float Speed = 120f;
    public static int XPValue = 3;
    public static int Size = 28;
    public static Color BaseColor = Color.Purple;
}
```

## 🎯 **Future Enemy Types (Ready to Implement)**

- **GroundEnemy**: Tanky, slow, high damage
- **FastEnemy**: Quick, weak, low damage  
- **TankEnemy**: Very tanky, very slow, very high damage

## 🎮 **In-Game Testing**

1. **Press P** to pause and see all hotkey options
2. **Use F1-F7** to adjust enemies in real-time
3. **Console output** shows current stat values
4. **Changes apply immediately** to new enemies

## 💡 **Pro Tips**

- **F7** resets everything if you mess up
- **Console messages** show exact stat values after changes
- **Global modifiers** affect all enemy types at once
- **Individual stats** can be tweaked per enemy type
- **Changes persist** until game restart or F7 reset

Perfect for balancing and testing different difficulty levels!