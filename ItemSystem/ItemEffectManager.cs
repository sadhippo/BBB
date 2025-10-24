using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BBB.ItemSystem
{
    public class ItemEffectManager
    {
        private List<ItemEffect> _activeEffects;
        private Player _player;
        
        public ItemEffectManager(Player player)
        {
            _player = player;
            _activeEffects = new List<ItemEffect>();
        }
        
        public void Update(GameTime gameTime)
        {
            // Update all active effects
            foreach (var effect in _activeEffects)
            {
                effect.Update(gameTime);
            }
            
            // Remove expired effects
            var expiredEffects = _activeEffects.Where(e => !e.IsActive).ToList();
            foreach (var effect in expiredEffects)
            {
                effect.Remove(_player);
                _activeEffects.Remove(effect);
            }
        }
        
        public void AddEffect(ItemEffect effect)
        {
            // Check if we already have this effect type
            var existingEffect = _activeEffects.FirstOrDefault(e => e.Type == effect.Type);
            if (existingEffect != null)
            {
                // Remove old effect and add new one (refresh duration)
                existingEffect.Remove(_player);
                _activeEffects.Remove(existingEffect);
            }
            
            // Apply and add the new effect
            effect.Apply(_player);
            _activeEffects.Add(effect);
        }
        
        public bool HasEffect(ItemEffectType type)
        {
            return _activeEffects.Any(e => e.Type == type && e.IsActive);
        }
        
        public ItemEffect GetEffect(ItemEffectType type)
        {
            return _activeEffects.FirstOrDefault(e => e.Type == type && e.IsActive);
        }
        
        public List<ItemEffect> GetActiveEffects()
        {
            return _activeEffects.Where(e => e.IsActive).ToList();
        }
        
        public void ClearAllEffects()
        {
            foreach (var effect in _activeEffects)
            {
                effect.Remove(_player);
            }
            _activeEffects.Clear();
        }
        
        // Reset for new level (keep effects)
        public void ResetForNextLevel()
        {
            // Keep all active effects when going to next level
        }
        
        // Reset for game restart (clear all effects)
        public void ResetForRestart()
        {
            ClearAllEffects();
        }
    }
}