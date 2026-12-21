using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorEntityData")]
	public class PVZPlayerIteratorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIterator";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

