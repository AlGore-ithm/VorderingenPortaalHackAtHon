create definer = root@`%` view Vordering.OverzichtVorderingen as
select `v`.`VorderingId`           AS `VorderingId`,
       `v`.`BurgerId`              AS `BurgerId`,
       `v`.`VorderingTypeId`       AS `VorderingTypeId`,
       `v`.`Bedrag`                AS `BedragVordering`,
       `v`.`BetaalTermijn`         AS `BetaalTermijn`,
       `v`.`Status`                AS `Status`,
       `b`.`Naam`                  AS `BurgerNaam`,
       `b`.`Bsn`                   AS `Bsn`,
       `vt`.`Naam`                 AS `VorderingTypeNaam`,
       `vt`.`VerhogingPercentage1` AS `VerhogingPercentage1`,
       `vt`.`VerhogingPercentage2` AS `VerhogingPercentage2`,
       `vt`.`OrganisatieId`        AS `OrganisatieId`,
       `o`.`Naam`                  AS `OrganisatieNaam`,
       `bt`.`Bedrag`               AS `BedragBetaling`,
       `bt`.`Datum`                AS `DatumBetaling`
from ((((`Vordering`.`Vordering` `v` join `Vordering`.`Burger` `b`
         on ((`v`.`BurgerId` = `b`.`BurgerId`))) join `Vordering`.`VorderingType` `vt`
        on ((`v`.`VorderingTypeId` = `vt`.`VorderingTypeId`))) join `Vordering`.`Organisatie` `o`
       on ((`vt`.`OrganisatieId` = `o`.`OrganisatieId`))) left join `Vordering`.`Betaling` `bt`
      on ((`v`.`VorderingId` = `bt`.`VorderingId`)));



create definer = root@`%` view Vordering.OverzichtVorderingenTotaal as
select `Vordering`.`OverzichtVorderingen`.`VorderingId`          AS `VorderingId`,
       `Vordering`.`OverzichtVorderingen`.`BurgerId`             AS `BurgerId`,
       `Vordering`.`OverzichtVorderingen`.`VorderingTypeId`      AS `VorderingTypeId`,
       `Vordering`.`OverzichtVorderingen`.`BedragVordering`      AS `BedragVordering`,
       `Vordering`.`OverzichtVorderingen`.`BetaalTermijn`        AS `BetaalTermijn`,
       `Vordering`.`OverzichtVorderingen`.`Status`               AS `Status`,
       `Vordering`.`OverzichtVorderingen`.`BurgerNaam`           AS `BurgerNaam`,
       `Vordering`.`OverzichtVorderingen`.`Bsn`                  AS `Bsn`,
       `Vordering`.`OverzichtVorderingen`.`VorderingTypeNaam`    AS `VorderingTypeNaam`,
       `Vordering`.`OverzichtVorderingen`.`VerhogingPercentage1` AS `VerhogingPercentage1`,
       `Vordering`.`OverzichtVorderingen`.`VerhogingPercentage2` AS `VerhogingPercentage2`,
       `Vordering`.`OverzichtVorderingen`.`OrganisatieId`        AS `OrganisatieId`,
       `Vordering`.`OverzichtVorderingen`.`OrganisatieNaam`      AS `OrganisatieNaam`,
       sum(`Vordering`.`OverzichtVorderingen`.`BedragBetaling`)  AS `TotaalBetaald`
from `Vordering`.`OverzichtVorderingen`
group by `Vordering`.`OverzichtVorderingen`.`VorderingId`, `Vordering`.`OverzichtVorderingen`.`BurgerId`,
         `Vordering`.`OverzichtVorderingen`.`VorderingTypeId`, `Vordering`.`OverzichtVorderingen`.`BedragVordering`,
         `Vordering`.`OverzichtVorderingen`.`BetaalTermijn`, `Vordering`.`OverzichtVorderingen`.`Status`,
         `Vordering`.`OverzichtVorderingen`.`BurgerNaam`, `Vordering`.`OverzichtVorderingen`.`Bsn`,
         `Vordering`.`OverzichtVorderingen`.`VerhogingPercentage1`,
         `Vordering`.`OverzichtVorderingen`.`VerhogingPercentage2`, `Vordering`.`OverzichtVorderingen`.`OrganisatieId`,
         `Vordering`.`OverzichtVorderingen`.`OrganisatieNaam`;

