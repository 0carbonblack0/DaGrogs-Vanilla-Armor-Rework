using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SPTarkov.Common.Extensions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Services.Mod;

namespace _DaGrogsArmorRemix;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.sp-tarkov.DaGrog.DaGrogsArmorRemix";
    public override string Name { get; init; } = "DaGrogsArmorRemix";
    public override string Author { get; init; } = "DaGrog";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    
    
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string? License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class EditArmor(
    ISptLogger<EditArmor> logger,
    LocaleService localeService,
    DatabaseServer databaseServer,
    DatabaseService databaseService,
    ItemHelper itemHelper)
    : IOnLoad
{

    public Task OnLoad()
    {
        //Material Properties
        
        EditArmorMaterialProperties();

        //Body Armor

        BigThor();

        SixB13Normal();

        SixB13M();

        SixB2();

        SixB23dash1();

        SixB23dash2();

        SixB43Zabralo();

        Gzhel();

        KirasaN();

        Module3M();

        ZhukGreen();

        ZhukPress();

        DRD();

        Defender2();

        RedutM();

        RedutT5();

        Trooper();

        Interceptor();

        Gen4Assault();

        Gen4Full();

        Gen4Mobility();

        Slick();

        UNTAR();

        ConcealableThor();

        KoraKulon();

        KorundVM();

        PACA();

        //Armored Rigs

        TacTec();

        SixB3TMdash01();

        SixB5dash15();

        SixB5dash16();

        ANAM1();

        ANAM2();

        A18();

        CPC();

        CQCAssault();

        CQCProtection();

        AVS();

        TagillaRig();

        GoonsCPC();

        MMAC();

        RBAV();

        Strandhogg();

        Bagariy();

        Banshee();

        Mod2();

        TV110();

        TV115();

        //Helmets And Faceshields

        Maska();

        NeosteelHelmetandShield();

        logger.Success("DaGrogs Armor Remix Mod Loaded, Armor Inserts Updated!");
        
        return Task.CompletedTask;
    }

    //Materials
    private void EditArmorMaterialProperties()
    {
        var itemDatabase = databaseServer.GetTables().Templates.Items;

        foreach (var (itemId, item) in itemDatabase)
        {
            {
                var props = item.Properties;
                if (props == null) continue;

                if (props.ArmorMaterial == ArmorMaterial.Ceramic)
                {
                    props.BluntThroughput = 0.0;
                }

                if (props.ArmorMaterial == ArmorMaterial.Glass)
                {
                    props.BluntThroughput = 0.0;
                }

                if (props.ArmorMaterial == ArmorMaterial.ArmoredSteel)
                {
                    props.BluntThroughput = 0.03;
                }

                if (props.ArmorMaterial == ArmorMaterial.Aluminium)
                {
                    props.BluntThroughput = 0.015;
                }

                if (props.ArmorMaterial == ArmorMaterial.Titan)
                {
                    props.BluntThroughput = 0.075;
                }

                if (props.ArmorMaterial == ArmorMaterial.Combined)
                {
                    props.BluntThroughput = 0.05;
                }

                if (props.ArmorMaterial == ArmorMaterial.UHMWPE)
                {
                    props.BluntThroughput = 0.15;
                }

                if (props.ArmorMaterial == ArmorMaterial.Aramid)
                {
                    props.BluntThroughput = 0.20;
                }

            }

        }
    }

    //Body Armor
    private void BigThor()
    {

        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Thor Chest
            if (id != "6575d561b15fef3dd4051670")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 90;
                    props.MaxDurability = 90;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Thor Back
            if (id != "6575d56b16c2762fba005818")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 85;
                    props.MaxDurability = 85;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Thor Left and Right
            if (id != "6575d57a16c2762fba00581c" && id != "6575d589b15fef3dd4051674")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 60;
                    props.MaxDurability = 60;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Thor Neck
            if (id != "6575d598b15fef3dd4051678")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {

            //Thor L and R Shoulder
            if (id != "6575d5b316c2762fba005824" && id != "6575d5bd16c2762fba005828")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {

            //Thor Groin Front
            if (id != "6575d5a616c2762fba005820")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void SixB13Normal()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //6b13 Front
            if (id != "654a8b0b0337d53f9102c2ae")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b13 Back
            if (id != "654a8976f414fcea4004d78b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }
        
        foreach (var (id, item) in items)
        {

            //6b13 Sides
            if (id != "654a8b3df414fcea4004d78f" && id != "654a8b80f414fcea4004d797")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b13 Collar
            if (id != "654a8ae00337d53f9102c2aa")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {

            //6b13 Groin Front
            if (id != "654a8bc5f414fcea4004d79b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }
    }

    private void SixB13M()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //6B13M Front
            if (id != "6575ea3060703324250610da")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 90;
                    props.MaxDurability = 90;
                }
            }
        }

        foreach (var (id, item) in items)
        {

            //6B13M Back
            if (id != "6575ea4cf6a13a7b7100adc4")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 60;
                    props.MaxDurability = 60;
                }
            }
        }

        foreach (var (id, item) in items)
        {

            //6B13M Sides
            if (id != "6575ea5cf6a13a7b7100adc8" && id != "6575ea6760703324250610de")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {

        //6B13M Collar
            if (id != "6575ea719c7cad336508e418")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6B13M Groin Front
            if (id != "6575ea7c60703324250610e2")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void SixB2()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //6b2 Front
            if (id != "656fd7c32668ef0402028fb9")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b2 Back
            if (id != "656fd89bf5a9631d4e042575")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 3;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }
    }

    private void SixB23dash1()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //6b23-1 Front
            if (id != "6571b27a6d84a2b8b6007f92")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Back
            if (id != "6571baa74cb80d995d0a1490")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Sides
            if (id != "6571baac6d84a2b8b6007fa3" && id != "6571bab0f41985531a038091")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Collar
            if (id != "6571babb4076795e5e07383f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 3;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Groin Front
            if (id != "6571bac34076795e5e073843")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Groin Back
            if (id != "6571bac34076795e5e073843")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 3;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void SixB23dash2()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //6b23-2 Front
            if (id != "65707fc348c7a887f2010432")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Back
            if (id != "6570800612755ae0d907acf8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Sides
            if (id != "65708070f65e2491bf00972c" && id != "657080a212755ae0d907ad04")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Collar
            if (id != "657080ca12755ae0d907ad5e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Groin Front
            if (id != "65708122f65e2491bf009755")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //6b23-1 Groin Back
            if (id != "65708165696fe382cf073255")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 15;
                    props.MaxDurability = 15;
                }
            }
        }
    }

    private void SixB43Zabralo()
    {

        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Zabralo Chest
            if (id != "6575ce3716c2762fba0057fd")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 110;
                    props.MaxDurability = 110;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Zabralo Back
            if (id != "6575ce45dc9932aed601c616")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 100;
                    props.MaxDurability = 100;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Zabralo Sides
            if (id != "6575ce5016c2762fba005802" && id != "6575ce5befc786cd9101a671")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 75;
                    props.MaxDurability = 75;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Zabralo Neck
            if (id != "6575ce6f16c2762fba005806")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Zabralo Shoulders
            if (id != "6575ce9db15fef3dd4051628" && id != "6575cea8b15fef3dd405162c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Zabralo Groin Front
            if (id != "6575ce8bdc9932aed601c61e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

    }

    private void Gzhel()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Gzhel Front
            if (id != "65732688d9d89ff7ac0d9c4c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gzhel Back
            if (id != "657326978c1cc6dcd9098b56")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 5;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gzhel Sides
            if (id != "657326a28c1cc6dcd9098b5a" && id != "657326b08c1cc6dcd9098b5e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gzhel Collar
            if (id != "657326bc5d3a3129fb05f36b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void KirasaN()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //KirasaN Front
            if (id != "65704de13e7bba58ea0285c8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KirasaN Back
            if (id != "65705c3c14f2ed6d7d0b7738")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 3;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KirasaN Sides
            if (id != "65705c777260e1139e091408" && id != "65705cb314f2ed6d7d0b773c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KirasaN Collar
            if (id != "65705cea4916448ae1050897")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 3;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }
    }

    private void Module3M()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Module3M Front
            if (id != "65702f87722744627e05cdb8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 3;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Module3M Back
            if (id != "65702fe593b7ea9c330f4ce8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 2;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Module3M Sides
            if (id != "6570305d93b7ea9c330f4ced" && id != "65703472c9030b928a0a8a78")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 2;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void ZhukGreen()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //ZhukGreen Front
            if (id != "65764275d8537eb26a0355e9")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukGreen Back
            if (id != "657642b0e6d5dd75f40688a5")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukGreen Sides
            if (id != "6576434820cc24d17102b148" && id != "657643732bc38ef78e076477")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukGreen Collar
            if (id != "657643a220cc24d17102b14c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 15;
                    props.MaxDurability = 15;
                }
            }
        }
    }

    private void ZhukPress()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //ZhukPress Front
            if (id != "6571dbd388ead79fcf091d71")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukPress Back
            if (id != "6571dbda88ead79fcf091d75")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 3;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukPress Sides
            if (id != "6571dbe07c02ae206002502e" && id != "6571dbeaee8ec43d520cf89e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ZhukPress Collar
            if (id != "6571dbef88ead79fcf091d79")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 3;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void DRD()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //DRD Front
            if (id != "6572e048371fccfbf909d5d8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //DRD Back
            if (id != "6572e059371fccfbf909d5dc")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 3;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //DRD Sides
            if (id != "6572e06219b4b511af012f89" && id != "6572e06819b4b511af012f8d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 3;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }
    }

    private void Defender2()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Defender2 Front
            if (id != "65732de75d3a3129fb05f3dd")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Defender2 Back
            if (id != "65732df4d0acf75aea06c87b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Defender2 Sides
            if (id != "65732e05d0acf75aea06c87f" && id != "65732e0f6784ca384b0167ad")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Defender2 Collar
            if (id != "65732e215d3a3129fb05f3e1")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 10;
                    props.MaxDurability = 10;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Defender2 Groin Front
            if (id != "65732e30dd8739f6440ef383")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void RedutM()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //RedutM Front
            if (id != "6575dd3e9e27f4a85e081142")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutM Back
            if (id != "6575dd519e27f4a85e081146")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutM Sides
            if (id != "6575dd64945bf78edd04c438" && id != "6575dd6e9d3a0ddf660b9047")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutM Collar
            if (id != "6575dd769d3a0ddf660b904b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutM Groin Front
            if (id != "6575dd800546f8b1de093df6")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutM Groin Back
            if (id != "6575dd94945bf78edd04c43c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 10;
                    props.MaxDurability = 10;
                }
            }
        }
    }

    private void RedutT5()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //RedutT5 Front
            if (id != "6575d9a79e27f4a85e08112d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 120;
                    props.MaxDurability = 120;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Back
            if (id != "6575d9b8945bf78edd04c427")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 105;
                    props.MaxDurability = 105;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Sides
            if (id != "6575d9c40546f8b1de093dee" && id != "6575d9cf0546f8b1de093df2")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 80;
                    props.MaxDurability = 80;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Collar
            if (id != "6575d9d8945bf78edd04c42b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Shoulders
            if (id != "6575da07945bf78edd04c433" && id != "6575da159e27f4a85e081131")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 60;
                    props.MaxDurability = 60;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Groin Front
            if (id != "6575d9e7945bf78edd04c42f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 70;
                    props.MaxDurability = 70;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RedutT5 Groin Back
            if (id != "6575d9f816c2762fba00588d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 5;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }
    }

    private void Trooper()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Trooper Front
            if (id != "6570e025615f54368b04fcb0")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Trooper Back
            if (id != "6570e0610b57c03ec90b96ef")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }
    }

    private void Interceptor()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Interceptor Front
            if (id != "6570f30b0921c914bf07964c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Interceptor Back
            if (id != "6570f35cd67d0309980a7acb")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Interceptor Sides
            if (id != "6570f3890b4ae5847f060dad" && id != "6570f3bb0b4ae5847f060db2")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void Gen4Assault()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Gen4Assault Front
            if (id != "6575c3b3dc9932aed601c5f4")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Assault Back
            if (id != "6575c3beefc786cd9101a5ed")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Assault Sides
            if (id != "6575c3cdc6700bd6b40e8a90" && id != "6575c3dfdc9932aed601c5f8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Assault Collar
            if (id != "6575c3ec52b7f8c76a05ee39")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Assault Shoulders
            if (id != "6575c3fd52b7f8c76a05ee3d" && id != "6575c40c52b7f8c76a05ee41")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void Gen4Full()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Gen4Full Front
            if (id != "6575c2adefc786cd9101a5d9")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 6;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Back
            if (id != "6575c2be52b7f8c76a05ee25")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Sides
            if (id != "6575c2cd52b7f8c76a05ee29" && id != "6575c2d852b7f8c76a05ee2d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 6;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Collar
            if (id != "6575c2e4efc786cd9101a5dd")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Shoulders
            if (id != "6575c2f7efc786cd9101a5e1" && id != "6575c30352b7f8c76a05ee31")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 6;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Groin Front
            if (id != "6575c31b52b7f8c76a05ee35")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 6;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Full Groin Back
            if (id != "6575c326c6700bd6b40e8a80")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void Gen4Mobility()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Front
            if (id != "6575c342efc786cd9101a5e5")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Back
            if (id != "6575c34bc6700bd6b40e8a84")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Sides
            if (id != "6575c35bc6700bd6b40e8a88" && id != "6575c366c6700bd6b40e8a8c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Collar
            if (id != "6575c373dc9932aed601c5ec")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Groin Front
            if (id != "6575c385dc9932aed601c5f0")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Gen4Mobility Groin Back
            if (id != "6575c390efc786cd9101a5e9")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void Slick()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Slick Front
            if (id != "6575e71760703324250610c3")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 60;
                    props.MaxDurability = 60;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Slick Back
            if (id != "6575e72660703324250610c7")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 6;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }
    }

    private void UNTAR()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //UNTAR Front
            if (id != "657044e971369562b300ce9b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //UNTAR Back
            if (id != "657045741bd9beedc40b7299")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 3;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //UNTAR Sides
            if (id != "657045b97e80617cee095bda" && id != "6570460471369562b300ce9f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 3;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void ConcealableThor()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //ConcealableThor Front
            if (id != "6572e5221b5bc1185508c24f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ConcealableThor Back
            if (id != "6572e52f73c0eabb700109a0")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ConcealableThor Sides
            if (id != "6572e53c73c0eabb700109a4" && id != "6572e54873c0eabb700109a8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void KoraKulon()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //KoraKulon Front
            if (id != "6570495b45d573133d0d6adb")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KoraKulon Back
            if (id != "657049d23425b19bbc0502f0")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }
    }

    private void KorundVM()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //KorundVM Front
            if (id != "65731b46cea9255e2102360a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 75;
                    props.MaxDurability = 75;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KorundVM Back
            if (id != "65731b4fcea9255e2102360e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 70;
                    props.MaxDurability = 70;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KorundVM Sides
            if (id != "65731b576e709cddd001ec3f" && id != "65731b60ff6dc44a7d068c4a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KorundVM Collar
            if (id != "65731b666e709cddd001ec43")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KorundVM Groin Front
            if (id != "65731b716e709cddd001ec47")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //KorundVM Groin Back
            if (id != "65731b6b6042b0f210020ef6")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void PACA()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //PACA Front
            if (id != "65703d866584602f7d057a8a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 3;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //PACA Back
            if (id != "65703fa06584602f7d057a8e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 2;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //PACA Sides
            if (id != "65703fe46a912c8b5c03468b" && id != "657040374e67e8ec7a0d261c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 2;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    //Armored Rigs
    private void TacTec()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //TacTec Front
            if (id != "6575bc88c6700bd6b40e8a57")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //TacTec Back
            if (id != "6575bca0dc9932aed601c5d7")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void SixB3TMdash01()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //SixB3TMdash01 Front
            if (id != "65764e1e2bc38ef78e076489")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB3TMdash01 Back
            if (id != "65764fae2bc38ef78e07648d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 3;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB3TMdash01 Groin Front
            if (id != "6576504b526e320fbe035783")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB3TMdash01 Groin Back
            if (id != "6576500f526e320fbe03577f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 3;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void SixB5dash15()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //SixB5dash15 Front
            if (id != "657087577f6d4590ac0d2109")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash15 Back
            if (id != "6570880f4a747dbb63005ee5")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash15 Collar
            if (id != "65708afe4a747dbb63005eee")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 10;
                    props.MaxDurability = 10;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash15 Groin Front
            if (id != "65708b4c4a747dbb63005ef3")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 15;
                    props.MaxDurability = 15;
                }
            }
        }
    }

    private void SixB5dash16()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //SixB5dash16 Front
            if (id != "65764a4cd8537eb26a0355ee")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash16 Back
            if (id != "65764bc22bc38ef78e076485")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 3;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash16 Collar
            if (id != "65764c39526e320fbe035777")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //SixB5dash16 Groin Front
            if (id != "65764c6b526e320fbe03577b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void ANAM1()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //ANAM1 Front
            if (id != "65730c0e292ecadbfa09ad49")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ANAM1 Back
            if (id != "65730c2213a2f660f60bea96")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ANAM1 Sides
            if (id != "65730c2b292ecadbfa09ad50" && id != "65730c35292ecadbfa09ad54")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void ANAM2()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //ANAM2 Front
            if (id != "6570f6e774d84423df065f21")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ANAM2 Back
            if (id != "6570f71dd67d0309980a7af8")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //ANAM2 Sides
            if (id != "6570f74774d84423df065f25" && id != "6570f79c4c65ab77a6015121")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void A18()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //A18 Front
            if (id != "6570e5100b57c03ec90b970a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //A18 Back
            if (id != "6570e479a6560e4ee50c2b02")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //A18 Sides
            if (id != "6570e5674cc0d2ab1e05edbb" && id != "6570e59b0b57c03ec90b970e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void CPC()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //CPC Front
            if (id != "6575ef599c7cad336508e453")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CPC Back
            if (id != "6575ef6bf6a13a7b7100b093")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CPC Sides
            if (id != "6575ef78da698a4e980677eb" && id != "6575ef7f9c7cad336508e457")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aluminium;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void CQCAssault()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //CQCAssault Front
            if (id != "6570fae34c65ab77a6015146")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCAssault Back
            if (id != "6570fa1f4c65ab77a601512f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCAssault Sides
            if (id != "6570fb22584a51c23e03251f" && id != "6570fb6ad3eefd23430f8c7c")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCAssault Collar
            if (id != "6570fb8f4c65ab77a601514d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCAssault Shoulders
            if (id != "6570fbdd74d84423df065f60" && id != "6570fc41d3eefd23430f8c83")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 5;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void CQCProtection()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //CQCProtection Front
            if (id != "65733312ca0ca984940a2d53")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCProtection Back
            if (id != "657333232cc8dfad2c0a3d97")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCProtection Sides
            if (id != "657333302cc8dfad2c0a3d9b" && id != "6573333eca0ca984940a2d57")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCProtection Collar
            if (id != "6573334aca0ca984940a2d5b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //CQCProtection Shoulders
            if (id != "65733375b7a8d286530e3dd7" && id != "6573337f2cc8dfad2c0a3da7")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void AVS()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //AVS Front
            if (id != "6570e83223c1f638ef0b0ede")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //AVS Back
            if (id != "6570e87c23c1f638ef0b0ee2")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 20;
                    props.MaxDurability = 20;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //AVS Groin Front
            if (id != "6570e90b3a5689d85f08db97")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void TagillaRig()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //TagillaRig Front
            if (id != "6575f5cbf6a13a7b7100b0bf")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 6;
                    props.Durability = 65;
                    props.MaxDurability = 65;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //TagillaRig Back
            if (id != "6575f5e1da698a4e98067869")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 70;
                    props.MaxDurability = 70;
                }
            }
        }
    }

    private void GoonsCPC()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //GoonsCPC Front
            if (id != "6575f24ff6a13a7b7100b09e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 5;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //GoonsCPC Back
            if (id != "6575f25ada698a4e98067836")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //GoonsCPC Sides
            if (id != "6575f2649cfdfe416f0399b8" && id != "6575f26d9c7cad336508e480")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 5;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void MMAC()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //MMAC Front
            if (id != "6572fc809a866b80ab07eb59")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //MMAC Back
            if (id != "6572fc8c9a866b80ab07eb5d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 3;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //MMAC Sides
            if (id != "6572fc989a866b80ab07eb61" && id != "6572fca39a866b80ab07eb65")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void RBAV()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //RBAV Front
            if (id != "6572f1ca4c8d903cc60c874e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RBAV Back
            if (id != "6572f1d60103b4a3270332db")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 3;
                    props.Durability = 70;
                    props.MaxDurability = 70;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RBAV Sides
            if (id != "6572f1e10103b4a3270332df" && id != "6572f1edea457732140ce875")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //RBAV Groin Front
            if (id != "6572f1f7ea457732140ce879")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Ceramic;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }
    }

    private void Strandhogg()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Strandhogg Front
            if (id != "6572eb0e55beba16bc04079f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Strandhogg Back
            if (id != "6572eb1b04ee6483ef039882")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 3;
                    props.Durability = 55;
                    props.MaxDurability = 55;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Strandhogg Sides
            if (id != "6572eb3004ee6483ef039886" && id != "6572eb3b04ee6483ef03988a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Strandhogg Groin Front
            if (id != "6572eb865b5eac12f10a03ee")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Combined;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void Bagariy()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Bagariy Front
            if (id != "657322988c1cc6dcd9098b2d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 60;
                    props.MaxDurability = 60;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Bagariy Back
            if (id != "657322a4cea9255e21023651")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 3;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Bagariy Sides
            if (id != "657322acd9d89ff7ac0d961b" && id != "657322b7d9d89ff7ac0d961f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }
    }

    private void Banshee()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Banshee Front
            if (id != "6573101e292ecadbfa09b389")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Banshee Back
            if (id != "6573102b292ecadbfa09b38d")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Banshee Sides
            if (id != "65731038292ecadbfa09b391" && id != "65731045f31d5be00e08a75a")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Aramid;
                    props.ArmorClass = 4;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }

    private void Mod2()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Mod2 Front
            if (id != "66b8b217c5d72b02774887b4")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Mod2 Back
            if (id != "66b8b20c5891c84aab75cb96")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Mod2 Sides
            if (id != "66b8b223a7f72d197e70bed3" && id != "66b8b22b78bbc0200425fb20")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void TV110()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //TV110 Front
            if (id != "6570df294cc0d2ab1e05ed74")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 45;
                    props.MaxDurability = 45;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //TV110 Back
            if (id != "6570df9c615f54368b04fca9")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.Titan;
                    props.ArmorClass = 4;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }
    }

    private void TV115()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //TV115 Front
            if (id != "6570653e89fd4926380b733e")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 4;
                    props.Durability = 40;
                    props.MaxDurability = 40;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //TV1115 Back
            if (id != "6570658a89fd4926380b7346")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.UHMWPE;
                    props.ArmorClass = 3;
                    props.Durability = 50;
                    props.MaxDurability = 50;
                }
            }
        }
    }

    //Helmets and Faceshields

    private void Maska()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Maska Helmet Top
            if (id != "6571133d22996eaf11088200")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Maska Helmet Back
            if (id != "6571138e818110db4600aa71")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Maska Ears
            if (id != "657112fa818110db4600aa6b")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }
    }

    private void NeosteelHelmetandShield()
    {
        var items = databaseService.GetItems();

        foreach (var (id, item) in items)
        {
            //Neosteel Helmet Top
            if (id != "657f9eb7e9433140ad0baf86")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 35;
                    props.MaxDurability = 35;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Neosteel Helmet Back
            if (id != "657f9ef6c6679fefb3051e1f")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 5;
                    props.Durability = 30;
                    props.MaxDurability = 30;
                }
            }
        }

        foreach (var (id, item) in items)
        {
            //Neosteel Faceshield
            if (id != "6570a88c8f221f3b210353b7")
            {
                continue;
            }

            {
                var props = item.Properties;
                if (props == null) continue;
                {
                    props.ArmorMaterial = ArmorMaterial.ArmoredSteel;
                    props.ArmorClass = 6;
                    props.Durability = 25;
                    props.MaxDurability = 25;
                }
            }
        }
    }
}


        
