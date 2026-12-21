using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MultipleActorScenarioEntityData")]
	public class MultipleActorScenarioEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public MultipleActorScenarioEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

