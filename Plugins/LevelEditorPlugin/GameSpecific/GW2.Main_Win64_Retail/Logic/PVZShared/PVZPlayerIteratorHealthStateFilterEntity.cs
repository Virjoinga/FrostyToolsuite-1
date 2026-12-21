using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorHealthStateFilterEntityData")]
	public class PVZPlayerIteratorHealthStateFilterEntity : PVZPlayerIteratorFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorHealthStateFilter";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorHealthStateFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

