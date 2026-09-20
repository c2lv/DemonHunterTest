using System.Globalization;
using Godot;
using HarmonyLib;
using DemonHunterTest.DemonHunterTestCode.Character;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens;
using static HarmonyLib.AccessTools;

namespace DemonHunterTest.DemonHunterTestCode.Patches;

// 덱 확인 화면(NDeckViewScreen)의 배경(_bg)과 정렬 버튼(카드유형/획득순/비용/이름순) 배경에
// 각각 단색 셰이더를 적용. 배경(142e0b)과 버튼(3c8a21, 같은 계열의 밝은 톤)을 다르게 둬서
// 버튼이 배경에 묻히지 않게 함.
// 실제 카드 프레임(NCard)은 건드리지 않음 — 카드 프레임은 DemonHunterTestCardPool.CustomFrame()이
// 반환하는 기존 커스텀 프레임 아트를 그대로 사용함 (둘 다 CardPool.FrameMaterial을 공유하는 구조라서
// 그쪽을 가로채면 카드 프레임 아트까지 같이 덮어써지므로, 대신 화면 쪽 노드를 직접 타겟팅함).
//
// 정렬 버튼은 _bg와 별개로 자기 자신만의 hsv 머티리얼(NCardViewSortButton._hsv)을 갖고 있고,
// NDeckViewScreen._Ready()가 끝나기 전에 SetHue()로 "h" 파라미터만 복사해가는 구조라
// _bg만 바꿔서는 버튼 색이 따라오지 않음. 그래서 버튼의 배경 노드(_button)의 Material 자체를
// 우리 단색 셰이더로 통째로 교체함.
[HarmonyPatch(typeof(NDeckViewScreen), "_Ready")]
public static class DemonHunterDeckViewBgPatch
{
    // 배경은 요청한 색 그대로, 버튼은 배경과 구분되도록 같은 계열의 밝은 톤을 사용
    // (바닐라도 배경/버튼 사이에 채도·밝기 차이를 둠 — deck_view_screen.tscn 참고).
    private const string BgColorHex = "142e0b";
    private const string ButtonColorHex = "3c8a21";

    private static ShaderMaterial? _bgMaterial;
    private static ShaderMaterial? _buttonMaterial;

    private static readonly FieldRef<NDeckViewScreen, Player> PlayerField =
        AccessTools.FieldRefAccess<NDeckViewScreen, Player>("_player");

    private static readonly FieldRef<NDeckViewScreen, Control> BgField =
        AccessTools.FieldRefAccess<NDeckViewScreen, Control>("_bg");

    private static readonly FieldRef<NDeckViewScreen, NCardViewSortButton> ObtainedSorterField =
        AccessTools.FieldRefAccess<NDeckViewScreen, NCardViewSortButton>("_obtainedSorter");

    private static readonly FieldRef<NDeckViewScreen, NCardViewSortButton> TypeSorterField =
        AccessTools.FieldRefAccess<NDeckViewScreen, NCardViewSortButton>("_typeSorter");

    private static readonly FieldRef<NDeckViewScreen, NCardViewSortButton> CostSorterField =
        AccessTools.FieldRefAccess<NDeckViewScreen, NCardViewSortButton>("_costSorter");

    private static readonly FieldRef<NDeckViewScreen, NCardViewSortButton> AlphabetSorterField =
        AccessTools.FieldRefAccess<NDeckViewScreen, NCardViewSortButton>("_alphabetSorter");

    private static readonly FieldRef<NCardViewSortButton, Control> SortButtonImageField =
        AccessTools.FieldRefAccess<NCardViewSortButton, Control>("_button");

    [HarmonyPostfix]
    private static void AfterReady(NDeckViewScreen __instance)
    {
        Player player = PlayerField(__instance);
        if (player?.Character?.CardPool is not DemonHunterTestCardPool)
        {
            return;
        }

        Control bg = BgField(__instance);
        if (bg != null)
        {
            bg.Material = GetOrCreateMaterial(BgColorHex, ref _bgMaterial);
        }

        RecolorSortButton(ObtainedSorterField(__instance));
        RecolorSortButton(TypeSorterField(__instance));
        RecolorSortButton(CostSorterField(__instance));
        RecolorSortButton(AlphabetSorterField(__instance));
    }

    private static void RecolorSortButton(NCardViewSortButton sorter)
    {
        if (sorter == null)
        {
            return;
        }

        Control buttonImage = SortButtonImageField(sorter);
        if (buttonImage != null)
        {
            buttonImage.Material = GetOrCreateMaterial(ButtonColorHex, ref _buttonMaterial);
        }
    }

    private static ShaderMaterial GetOrCreateMaterial(string colorHex, ref ShaderMaterial? cache)
    {
        if (cache != null)
        {
            return cache;
        }

        Color color = new(colorHex);
        string r = color.R.ToString("F6", CultureInfo.InvariantCulture);
        string g = color.G.ToString("F6", CultureInfo.InvariantCulture);
        string b = color.B.ToString("F6", CultureInfo.InvariantCulture);
        // 원본 텍스처의 밝기(음영/하이라이트 = "밑그림")만 추출해서 목표 색상에 곱함.
        // RGB 색상 자체는 항상 target_color 계열로 고정되면서, 명암 디테일은 그대로 유지됨.
        string code = "shader_type canvas_item;\n"
            + $"uniform vec4 target_color : source_color = vec4({r}, {g}, {b}, 1.0);\n"
            + "void fragment() {\n"
            + "    vec4 tex = texture(TEXTURE, UV);\n"
            + "    float luminance = dot(tex.rgb, vec3(0.299, 0.587, 0.114));\n"
            + "    COLOR = vec4(target_color.rgb * luminance, target_color.a * tex.a);\n"
            + "}\n";

        Shader shader = new() { Code = code };
        cache = new ShaderMaterial { Shader = shader };
        return cache;
    }
}
