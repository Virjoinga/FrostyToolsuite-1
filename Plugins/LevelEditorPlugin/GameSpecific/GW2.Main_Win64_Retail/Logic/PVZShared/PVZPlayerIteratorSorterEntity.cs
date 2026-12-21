using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorSorterEntityData")]
	public class PVZPlayerIteratorSorterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorSorter";

		public PVZPlayerIteratorSorterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

