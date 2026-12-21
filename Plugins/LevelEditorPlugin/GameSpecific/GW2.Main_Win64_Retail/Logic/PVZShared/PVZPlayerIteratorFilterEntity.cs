using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPlayerIteratorFilterEntityData")]
	public class PVZPlayerIteratorFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPlayerIteratorFilter";

		public PVZPlayerIteratorFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

