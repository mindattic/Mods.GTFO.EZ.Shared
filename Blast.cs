using System;
using System.Collections.Generic;
using AK;
using Agents;
using AssetShards;
using Enemies;
using FX_EffectSystem;
using LevelGeneration;
using UnityEngine;

namespace MindAttic.GTFO.Shared;

// The family's one grenade blast (GES-T40): area damage and stagger with falloff, door locks in reach, and the
// bang and trip-mine explosion effect. Taken from GTFO.EZ.AbsurdWeapons' copy, which GTFO.EZ.AbsurdItems ported and
// let drift (it lifts the line-of-sight start 0.2 m blind, so a blast under a low ceiling sees the floor above).
// The flash stays in each mod: it is a MonoBehaviour, and Il2Cpp injects types by full name, so a shared one would
// collide between two installed family mods. Needs SharedOwner.cs (for the log).
internal static class Blast
{
    private const string TripMineExplosion = "Assets/AssetPrefabs/FX_Effects/FX_Tripmine.prefab";
    private static FX_Pool? pool;
    private static bool effectFailed, effectLogged;

    /// <summary>
    /// Damage and stagger to every living enemy within `radius` of `center` that the center can see (not through
    /// walls), once each through its limb nearest the center, then every door lock in reach. Full damage out to
    /// `innerRadius`, falling linearly to `edgeDamageFraction` of it at `radius` (<see cref="BlastFalloff.At"/>;
    /// 0 for `innerRadius` falls off from the center). `spared` (a direct-hit target already damaged) is skipped.
    /// Uses the bullet damage path, so it syncs: call it only on the attacker's own game. Returns the enemies hit.
    /// </summary>
    internal static List<EnemyAgent> Damage(Vector3 center, float innerRadius, float radius, float damage, float edgeDamageFraction,
        float staggerMulti, Agent source, uint gearCategoryId, string logName, EnemyAgent? spared = null)
    {
        var caught = new List<EnemyAgent>();
        var nearestLimb = new Dictionary<IntPtr, (Dam_EnemyDamageLimb Limb, Vector3 Point, float Distance)>();
        foreach (var collider in Physics.OverlapSphere(center, radius, LayerManager.MASK_ENEMY_DAMAGABLE))
        {
            var limb = collider.GetComponent<Dam_EnemyDamageLimb>();
            var enemy = limb?.m_base?.Owner;
            if (limb == null || enemy == null || !enemy.Alive) continue;
            if (spared != null && enemy.Pointer == spared.Pointer) continue;

            var point = collider.ClosestPoint(center);
            var distance = Vector3.Distance(center, point);
            if (nearestLimb.TryGetValue(enemy.Pointer, out var known) && known.Distance <= distance) continue;
            nearestLimb[enemy.Pointer] = (limb, point, distance);
        }

        // Lifted slightly off the floor so a low wall edge doesn't block the whole burst - but never up into a
        // ceiling just above (a blast under it would then see the floor above).
        var lift = Physics.Raycast(center, Vector3.up, out var roof, 0.25f, LayerManager.MASK_WORLD) ? Mathf.Max(0f, roof.distance - 0.05f) : 0.2f;
        var from = center + Vector3.up * lift;
        foreach (var (limb, point, distance) in nearestLimb.Values)
        {
            if (Physics.Linecast(from, point, LayerManager.MASK_WORLD)) continue;

            var falloff = BlastFalloff.At(distance, innerRadius, radius, edgeDamageFraction);
            var direction = (point - center).sqrMagnitude > 0.0001f ? (point - center).normalized : Vector3.up;
            limb.BulletDamage(damage * falloff, source, point, direction, -direction,
                allowDirectionalBonus: false, staggerMulti, 1f, gearCategoryId);
            if (limb.m_base?.Owner != null) caught.Add(limb.m_base.Owner);
        }
        Locks(center, radius, damage, source, logName);
        return caught;
    }

    /// <summary>
    /// Every door lock (padlock) within `radius` of `center` that it can see, once each, at full `damage`. Vanilla
    /// bullets and swings break locks through <see cref="LG_WeakLockDamage"/>, but a blast only looks for enemy
    /// limbs, so without this it passes a lock by. The lock's own door is world geometry, so only a wall well short
    /// of the lock blocks it. Attacker's game only, same as <see cref="Damage"/>.
    /// </summary>
    internal static void Locks(Vector3 center, float radius, float damage, Agent source, string logName)
    {
        var struck = new HashSet<IntPtr>();
        foreach (var collider in Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide))
        {
            var target = collider.GetComponentInParent<LG_WeakLockDamage>();
            if (target == null || !struck.Add(target.Pointer)) continue;
            var point = collider.ClosestPoint(center);
            var line = point - center;
            if (line.magnitude > 0.5f && Physics.Raycast(center, line.normalized, line.magnitude - 0.4f, LayerManager.MASK_WORLD)) continue;
            var direction = line.sqrMagnitude > 0.0001f ? line.normalized : Vector3.forward;
            try
            {
                target.BulletDamage(damage, source, point, direction, -direction);
            }
            catch (Exception e)
            {
                SharedOwner.Log.LogWarning($"{logName} lock damage failed: {e.Message}");
            }
        }
    }

    /// <summary>
    /// The blast's sound and look on this game: the frag grenade bang and the trip mine's explosion effect (flash
    /// only if the effect isn't loaded; a failing effect is warned once and not tried again). The mod spawns its own
    /// flash. Every game that sees the blast calls it.
    /// </summary>
    internal static void Show(Vector3 position, string logName)
    {
        CellSound.Post(EVENTS.FRAGGRENADEEXPLODE, position);
        if (effectFailed) return;
        try
        {
            if (pool == null) pool = MineDeployerInstance_Detonate_Explosive.s_explosionPool; // Unity null: destroyed at level cleanup
            if (pool == null)
            {
                var prefab = AssetShardManager.GetLoadedAsset<GameObject>(TripMineExplosion);
                if (prefab != null) pool = FX_Manager.GetEffectPool(prefab);
            }
            if (!effectLogged)
            {
                effectLogged = true;
                SharedOwner.Log.LogInfo($"{logName} grenade explosion effect: {(pool != null ? "trip mine explosion" : "none loaded (flash only)")}.");
            }
            pool?.AquireEffect()?.Play(null, position, Quaternion.identity);
        }
        catch (Exception e)
        {
            effectFailed = true;
            SharedOwner.Log.LogWarning($"{logName} grenade explosion effect unavailable: {e.Message}");
        }
    }
}
