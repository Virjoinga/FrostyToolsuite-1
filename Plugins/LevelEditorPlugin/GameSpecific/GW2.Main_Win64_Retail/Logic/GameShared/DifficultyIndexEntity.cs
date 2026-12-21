using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DifficultyIndexEntityData")]
	public class DifficultyIndexEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DifficultyIndex";
		public override dynamic Realm => Data.Realm;

		public DifficultyIndexEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

