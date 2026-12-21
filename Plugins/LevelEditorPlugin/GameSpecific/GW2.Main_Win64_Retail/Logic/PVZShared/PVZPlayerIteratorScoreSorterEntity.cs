using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorScoreSorterEntityData")]
	public class PVZPlayerIteratorScoreSorterEntity : PVZPlayerIteratorSorterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorScoreSorter";
		public override dynamic Realm => Data.Realm;

		public PVZPlayerIteratorScoreSorterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

