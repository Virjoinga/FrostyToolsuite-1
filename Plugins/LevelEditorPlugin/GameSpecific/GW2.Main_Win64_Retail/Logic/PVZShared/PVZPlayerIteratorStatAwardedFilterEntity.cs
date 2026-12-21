using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorStatAwardedFilterEntityData")]
	public class PVZPlayerIteratorStatAwardedFilterEntity : PVZPlayerIteratorFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorStatAwardedFilter";

		public PVZPlayerIteratorStatAwardedFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

