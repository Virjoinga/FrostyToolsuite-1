using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CoverPeekEntityData")]
	public class CoverPeekEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CoverPeek";

		public CoverPeekEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

