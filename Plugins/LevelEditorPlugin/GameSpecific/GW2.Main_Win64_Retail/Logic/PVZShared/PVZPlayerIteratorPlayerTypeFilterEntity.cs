using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorPlayerTypeFilterEntityData")]
	public class PVZPlayerIteratorPlayerTypeFilterEntity : PVZPlayerIteratorFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorPlayerTypeFilter";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorPlayerTypeFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

