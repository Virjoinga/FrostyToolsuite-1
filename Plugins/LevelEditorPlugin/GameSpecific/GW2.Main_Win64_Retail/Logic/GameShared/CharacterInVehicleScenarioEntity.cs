using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterInVehicleScenarioEntityData")]
	public class CharacterInVehicleScenarioEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterInVehicleScenario";
		public override dynamic Realm => Data.Realm;

		public CharacterInVehicleScenarioEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

