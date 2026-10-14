using RoR2;
using RoR2.Achievements;
using System;
using System.Collections.Generic;
using System.Text;

namespace SM64BBF.Achievments
{
    [RegisterAchievement("SM64_BBF_RegigigasKillKingBobomb", "Skins.Regigigas.KingBobomb", null, 3u, typeof(RegigigasKillKingBobombServerAchievment))]
    public class RegigigasKillKingBobomb : BaseAchievement
    {
        public class RegigigasKillKingBobombServerAchievment : BaseServerAchievement
        {
            private BodyIndex kingBobombIndex;

            public override void OnInstall()
            {
                base.OnInstall();
                kingBobombIndex = BodyCatalog.FindBodyIndex("KingBobomb2Body");
                GlobalEventManager.onDeathProcServer += GlobalEventManager_onDeathProcServer;
            }

            private void GlobalEventManager_onDeathProcServer(DamageReport obj)
            {
                if(obj.victimBody && obj.victimBody.bodyIndex == kingBobombIndex && IsCurrentBody(obj.damageInfo.attacker))
                {
                    Grant();
                }
            }

            public override void OnUninstall()
            {
                GlobalEventManager.onDeathProcServer -= GlobalEventManager_onDeathProcServer;
                base.OnUninstall();
            }
        }

        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("RegigigasPlayerBody");
        }

        public override void OnBodyRequirementMet()
        {
            base.OnBodyRequirementMet();
            SetServerTracked(true);

        }

        public override void OnBodyRequirementBroken()
        {
            SetServerTracked(false);
            base.OnBodyRequirementBroken();
        }
    }
}
