using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIDamageTagEntityData")]
	public class UIDamageTagEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDamageTag";

		public UIDamageTagEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

