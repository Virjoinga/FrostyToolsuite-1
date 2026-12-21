using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CannedScenarioEntityData")]
	public class CannedScenarioEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CannedScenario";

		public CannedScenarioEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

