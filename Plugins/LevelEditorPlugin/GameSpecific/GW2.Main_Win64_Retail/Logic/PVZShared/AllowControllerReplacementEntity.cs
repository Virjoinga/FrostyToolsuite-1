using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AllowControllerReplacementEntityData")]
	public class AllowControllerReplacementEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AllowControllerReplacement";

		public AllowControllerReplacementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

