using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PrioritizeTargetEntityData")]
	public class PrioritizeTargetEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PrioritizeTarget";

		public PrioritizeTargetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

