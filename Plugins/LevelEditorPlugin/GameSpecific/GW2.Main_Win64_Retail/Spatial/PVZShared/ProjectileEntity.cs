using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ProjectileEntityData")]
	public class ProjectileEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public ProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

