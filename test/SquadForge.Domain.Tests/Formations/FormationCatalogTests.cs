using System;
using System.Linq;
using Microsoft.Extensions.Options;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Formations;
using Xunit;

namespace SquadForge.Formations;

public class FormationCatalogTests
{
    private static FormationCatalog CreateCatalog()
    {
        var options = new SquadForgeFormationOptions();
        options.Formations.AddRange(DefaultFormations.All);
        return new FormationCatalog(Options.Create(options));
    }

    [Fact]
    public void Every_default_formation_fields_the_right_number_of_players_with_one_keeper()
    {
        foreach (var formation in DefaultFormations.All)
        {
            formation.Slots.Count.ShouldBe(formation.Format.GetPlayersOnPitch(), formation.Code);
            formation.Slots.Count(s => s.Position == PlayerPosition.Goalkeeper).ShouldBe(1, formation.Code);
            formation.Slots.ShouldAllBe(s => s.X >= 0 && s.X <= 100 && s.Y >= 0 && s.Y <= 100);
        }
    }

    [Fact]
    public void Formation_codes_are_unique()
    {
        DefaultFormations.All.Select(f => f.Code).ShouldBeUnique();
    }

    [Fact]
    public void Every_match_format_has_formations()
    {
        var catalog = CreateCatalog();

        foreach (var format in Enum.GetValues<MatchFormat>())
        {
            catalog.GetList(format).ShouldNotBeEmpty(format.ToString());
        }
    }

    [Fact]
    public void Codes_describe_format_and_shape()
    {
        var formation = CreateCatalog().Get("11v11-4-2-3-1");

        formation.Shape.ShouldBe("4-2-3-1");
        formation.Format.ShouldBe(MatchFormat.ElevenASide);
    }

    [Fact]
    public void Unknown_codes_are_a_business_error()
    {
        Action get = () => CreateCatalog().Get("7v7-9-9-9");

        get.ShouldFailWith(ExceptionCodes.Lineup.FormationNotFound);
    }
}
