using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerIteratorEntityData")]
	public class PlayerIteratorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerIterator";
		public override dynamic Realm => Data.Realm;

		public PlayerIteratorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

