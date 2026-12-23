using System;
using System.Collections.Generic;
using R2API;
using RigsArsenal.Items;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using static RigsArsenal.RigsArsenal;

namespace RigsArsenal.Buffs
{
    public class ReactiveArmourPlatingBuff : Buff
    {
        public override string Name => "ReactiveArmourPlatingBuff";
        public override bool canStack => false;
        public override bool isDebuff => false;
        public override Color BuffColor => Color.white;
        public override Sprite Icon => MainAssets.LoadAsset<Sprite>("ReactiveArmourPlatingBuff.png");

        private float armour = ReactiveArmourPlating.armourPerStack?.Value ?? 0f;

        public override void SetupHooks()
        {
            // While the buff is active, gain +20 armour per stack (Base).
            R2API.RecalculateStatsAPI.GetStatCoefficients += (self, args) =>
            {
                var _itemDef = ItemList.Find(x => x.NameToken.Equals("REACTIVEARMOURPLATING"));
                var itemDef = _itemDef?.itemDef;

                if(!itemDef || !self || !self.inventory) { return; }
                if(!self.HasBuff(buffDef)) {  return; }

                var count = self.inventory.GetItemCountEffective(itemDef);

                if (count > 0)
                {
                    args.armorAdd += armour * count;
                }
            };
        }
    }
}