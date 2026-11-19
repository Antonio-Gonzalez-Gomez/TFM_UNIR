using System.Collections.Generic;
using UnityEngine;

public class HoverInfo
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Vector2 Position { get; set; }
    public List<string> AdditionalTitle { get; set; }
    public List<string> AdditionalDescription { get; set; }
    public int AdditionalInfoXPosition { get; set; }

    private readonly Vector3 cardPositionInc = new Vector3(0, 2.5f, 0);
    private readonly Vector3 augmentPositionInc = new Vector3(3f, 0, 0);
    private readonly int leftInfo = 160;
    private readonly int rightInfo = -220;




    public HoverInfo(CardInstance card)
    {
        Title = card.cartaBase.StringNombre();
        Description = TextUtils.PointsText(card.puntos);
        Position = card.transform.position + cardPositionInc;
        AdditionalTitle = new List<string>();
        AdditionalDescription = new List<string>();
        AdditionalInfoXPosition = leftInfo;

        ModifierBase alpha = card.GetMod(ModifierType.Alpha);
        ModifierBase beta = card.GetMod(ModifierType.Beta);
        ModifierBase gamma = card.GetMod(ModifierType.Gamma);

        if (alpha != null)
        {
            Description += "\n" + TextUtils.Alpha + alpha.Data.modName + TextUtils.End;
            AdditionalTitle.Add(alpha.Data.modName);
            AdditionalDescription.Add(alpha.GetDescription());
        }

        if (beta != null)
        {
            Description += "\n" + TextUtils.Beta + beta.Data.modName + TextUtils.End;
            AdditionalTitle.Add(beta.Data.modName);
            AdditionalDescription.Add(beta.GetDescription());
        }

        if (gamma != null)
        {
            Description += "\n" + TextUtils.Gamma + gamma.Data.modName + TextUtils.End;
            AdditionalTitle.Add(gamma.Data.modName);
            AdditionalDescription.Add(gamma.GetDescription());
        }
    }

    public HoverInfo(AugmentInstance augment)
    {
        AugmentData data = augment.data;
        Title = data.Rarity.ToString() + ": Tier " + data.Tier;
        Description = data.Description;
        Position = augment.transform.position + augmentPositionInc;
        AdditionalInfoXPosition = rightInfo;

        AdditionalTitle = new List<string>();
        AdditionalDescription = new List<string>();

        AugmentData nextTier = data.NextTier;
        if (nextTier != null)
        {
            AdditionalTitle.Add("Siguiente tier");
            AdditionalDescription.Add(data.XPDescription + " (" + data.CurrentXP + "/" + data.TargetXP + ")");
            while (nextTier != null)
            {
                AdditionalTitle.Add("Tier " +  nextTier.Tier);
                AdditionalDescription.Add(nextTier.Description);
                nextTier = nextTier.NextTier;
            }

        }
    }
}
