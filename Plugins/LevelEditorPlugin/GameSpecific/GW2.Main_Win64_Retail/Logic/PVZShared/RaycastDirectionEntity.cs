using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RaycastDirectionEntityData")]
	public class RaycastDirectionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RaycastDirection";

		public RaycastDirectionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

