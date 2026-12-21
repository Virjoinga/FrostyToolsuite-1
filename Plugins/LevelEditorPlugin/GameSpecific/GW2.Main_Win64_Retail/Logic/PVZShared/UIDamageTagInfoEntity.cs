using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIDamageTagInfoEntityData")]
	public class UIDamageTagInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDamageTagInfo";

		public UIDamageTagInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

