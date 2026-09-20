using BaseLib.Abstracts;
using DemonHunterTest.DemonHunterTestCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace DemonHunterTest.DemonHunterTestCode.Character;

public class DemonHunterTestCardPool : CustomCardPoolModel
{
    public override string Title => DemonHunterTest.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();

    /* H=1,S=1,V=1은 hsv.gdshader 기준 무변환(원본 그대로 통과)임 — h=1(=0)은 색상 회전 없음,
    s=1은 채도 유지, v=1은 밝기 유지. 아래 CustomFrame()이 반환하는 커스텀 아트가 이미
    원하는 색으로 그려져 있으므로, 여기서 굳이 재색상화하지 않고 그대로 통과시킴.
    (덱 확인 화면 배경만 별도 색을 적용하는 건 Patches/DemonHunterDeckViewBgPatch.cs에서 처리) */
    public override float H => 1f;
    public override float S => 1f;
    public override float V => 1f;

    public override Texture2D? CustomFrame(CustomCardModel card)
    {
        CardType type = card.Type;
        return type switch
        {
            CardType.Attack => PreloadManager.Cache.GetAsset<Texture2D>("card_frame_attack_s.png".ImagePath()),
            CardType.Power => PreloadManager.Cache.GetAsset<Texture2D>("card_frame_power_s.png".ImagePath()),
            _ => PreloadManager.Cache.GetAsset<Texture2D>("card_frame_skill_s.png".ImagePath()),
        };
    }

    //Color of small card icons
    public override Color DeckEntryCardColor => new("142e0b");

    public override bool IsColorless => false;
}