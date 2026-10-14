using R2API.Utils;
using RegigigasMod.Modules;
using RoR2;
using RoR2.ContentManagement;
using RoR2.Skills;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SM64BBF
{
    public static class RegigigasCompat
    {
        private static bool? _enabled;

        public static bool enabled
        {
            get
            {
                if (_enabled == null)
                {
                    _enabled = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.rob.RegigigasMod");
                }
                return (bool)_enabled;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static void SetupKingBobombBody(GameObject characterBody)
        {
            characterBody.GetComponent<CharacterBody>().preferredInitialStateType = new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.SpawnState));

            var components = characterBody.GetComponents<EntityStateMachine>();
            foreach (var component in components)
            {
                if (component.customName == "Body")
                {
                    component.mainStateType = new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.MainState));
                    component.initialStateType = new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.SpawnState));
                }
            }
            characterBody.GetComponent<CharacterDeathBehavior>().deathState = new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.DeathState));

            characterBody.AddComponent<RegigigasMod.Modules.Components.RegigigasController>();
            characterBody.AddComponent<RegigigasMod.Modules.Components.RegigigasFlashController>();
            characterBody.AddComponent<RegigigasMod.Modules.Components.SlowStartController>();

            var footstepsController = characterBody.GetComponentInChildren<FootstepHandler>();
            footstepsController.footstepDustPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/GenericHugeFootstepDust.prefab").WaitForCompletion();
            footstepsController.enableFootstepDust = true;
        }

        public static void SetupPrimarySkill(SkillDef primary)
        {
            SetupSkillActivationState(primary, new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.GrabAttempt)));
        }

        public static void SetupSecondarySkill(SkillDef secondary)
        {
            SetupSkillActivationState(secondary, new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.Stomp)));
        }

        public static void SetupUtilitySkill(SkillDef utility)
        {
            SetupSkillActivationState(utility, new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.BounceStart))); // this is not registered to the catalog so we do it ourselves
        }

        public static void RegisterMissingEntityStates(ContentPack contentPack)
        {
            contentPack.entityStateTypes.Add(new Type[] { typeof(RegigigasMod.SkillStates.Regigigas.BounceStart) }); // if rob fixes it double registration should not cause any issues, I hope
            contentPack.entityStateTypes.Add(new Type[] { typeof(RegigigasMod.SkillStates.Regigigas.Bounce) });
        }

        public static void SetupSpecialSkill(SkillDef special)
        {
            SetupSkillActivationState(special, new EntityStates.SerializableEntityStateType(typeof(RegigigasMod.SkillStates.Regigigas.Revenge)));
        }

        private static void SetupSkillActivationState(SkillDef skill, EntityStates.SerializableEntityStateType activationState)
        {
            if (skill)
            {
                skill.activationState = activationState;
            }
            else
            {
                Log.Warning("KingBobomb: Skill for activation state " + activationState + "doesn't exist.");
            }
        }

        public static void CreateRegigigasSkin()
        {
            if (!SM64BBFContent.skinRegigigasKingBobomb)
            {
                return;
            }

            var survivorDef = RoR2.ContentManagement.ContentManager._survivorDefs.FirstOrDefault(survivorDef => survivorDef.bodyPrefab && survivorDef.bodyPrefab.name == SM64BBFContent.skinRegigigasKingBobomb.bodyPrefabNameCatalog);
            if (!survivorDef)
            {
                return;
            }

            // rob doesn't give a shit so lobby model doesn't have modelskincontroller...
            //var modelSkinControllerDisplay = survivorDef.displayPrefab.GetComponentInChildren<ModelSkinController>();
            //if (!modelSkinControllerDisplay)
            //{
            //    Log.Warning($"Survivor {survivorDef} somehow doesn't have ModelSkinController on its displayPrefab. Doing nothing...");
            //    return;
            //}

            var modelSkinControllerBody = survivorDef.bodyPrefab.GetComponentInChildren<ModelSkinController>();
            if (!modelSkinControllerBody)
            {
                Log.Warning($"Survivor {survivorDef} somehow doesn't have ModelSkinController on its bodyPrefab. Doing nothing...");
                return;
            }

            var skinDef = SM64BBFContent.skinRegigigasKingBobomb.CreateSkinDef(survivorDef.bodyPrefab);
            //HG.ArrayUtils.ArrayAppend(ref modelSkinControllerDisplay.skins, in skinDef);
            HG.ArrayUtils.ArrayAppend(ref modelSkinControllerBody.skins, in skinDef);
        }
    }
}
