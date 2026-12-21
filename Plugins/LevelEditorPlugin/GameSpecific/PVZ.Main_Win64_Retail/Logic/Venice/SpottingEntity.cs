using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpottingEntityData")]
	public class SpottingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Spotting";
		public override dynamic Realm => Data.Realm;

		public SpottingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

